using System;
using System.IO;
using System.Linq;
using TagLib;

class Program
{
    static readonly string[] exts = { ".mp3", ".flac", ".m4a", ".aac", ".ogg", ".opus", ".wav", ".aiff", ".alac", ".wma" };

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Décalage +10 du tag 'Track number' (récursif) ===");
        Console.Write("Dossier racine : ");
        var root = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
        {
            Console.WriteLine("❌ Dossier invalide.");
            return;
        }

        var files = Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories)
            .Where(p => exts.Contains(Path.GetExtension(p), StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (files.Count == 0) { Console.WriteLine("Aucun fichier audio trouvé."); return; }

        int updated = 0, skipped = 0, errors = 0;

        foreach (var path in files)
        {
            try
            {
                using var tf = TagLib.File.Create(path);

                uint track = tf.Tag.Track; // 0 = vide
                if (track == 0)
                {
                    skipped++;
                    continue;
                }

                // +10 avec garde-fou à 999
                uint newTrack = track + 10;
                if (newTrack > 999) newTrack = 999;

                if (newTrack != track)
                {
                    tf.Tag.Track = newTrack;
                    tf.Save();
                    Console.WriteLine($"✔ {Rel(root, path)} : {track:D3} → {newTrack:D3}");
                    updated++;
                }
                else
                {
                    Console.WriteLine($"· {Rel(root, path)} : inchangé ({track:D3})");
                    skipped++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ {Rel(root, path)} : {ex.Message}");
                errors++;
            }
        }

        Console.WriteLine($"\nTerminé. Modifiés : {updated} | Ignorés : {skipped} | Erreurs : {errors}");
        Console.WriteLine("Astuce : pour annuler, refais tourner une version qui soustrait 10.");
    }

    static string Rel(string root, string path) =>
        path.StartsWith(root, StringComparison.OrdinalIgnoreCase)
            ? path.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar)
            : path;
}
