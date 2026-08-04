using LibSMTC;
using System;
using System.Threading.Tasks;
using Windows.Media;

namespace LibSMTC.Sample
{
    class Program
    {
        static void Main(string[] args)
        {
            MainAsync(args).GetAwaiter().GetResult();
        }

        static async Task MainAsync(string[] args)
        {
            using (var smtc = new LibSmtcController())
            {
                smtc.SetButtons(new SmtcButtonOptions
                {
                    PlayEnabled = true,
                    PauseEnabled = true,
                    StopEnabled = true,
                    NextEnabled = true,
                    PreviousEnabled = true,
                    FastForwardEnabled = true,
                    RewindEnabled = true
                });

                smtc.SetMusicMetadata(
                    title: "Sample Track",
                    artist: "Sample Artist",
                    albumTitle: "Sample Album",
                    albumArtist: "Sample Artist",
                    trackNumber: 1,
                    albumTrackCount: 10,
                    genres: new[] { "Sample", "Demo" });

                if (args.Length > 0)
                {
                    await smtc.SetThumbnailFromFileAsync(args[0]);
                }

                var duration = TimeSpan.FromMinutes(4);
                var position = TimeSpan.Zero;
                smtc.SetTimeline(position, duration);
                smtc.Play();

                smtc.PlayRequested += (s, e) =>
                {
                    smtc.Play();
                    Console.WriteLine("OS requested: Play");
                };
                smtc.PauseRequested += (s, e) =>
                {
                    smtc.Pause();
                    Console.WriteLine("OS requested: Pause");
                };
                smtc.StopRequested += (s, e) =>
                {
                    smtc.Stop();
                    Console.WriteLine("OS requested: Stop");
                };
                smtc.NextRequested += (s, e) => Console.WriteLine("OS requested: Next");
                smtc.PreviousRequested += (s, e) => Console.WriteLine("OS requested: Previous");
                smtc.FastForwardRequested += (s, e) => Console.WriteLine("OS requested: FastForward");
                smtc.RewindRequested += (s, e) => Console.WriteLine("OS requested: Rewind");
                smtc.SeekRequested += (s, e) =>
                {
                    position = e.Position;
                    smtc.SetTimeline(position, duration);
                    Console.WriteLine($"OS requested: Seek to {position:mm\\:ss}");
                };
                smtc.ShuffleChangeRequested += (s, e) =>
                {
                    smtc.IsShuffleActive = e.ShuffleEnabled;
                    Console.WriteLine($"OS requested: Shuffle {(e.ShuffleEnabled ? "On" : "Off")}");
                };
                smtc.RepeatModeChangeRequested += (s, e) =>
                {
                    smtc.RepeatMode = e.RepeatMode;
                    Console.WriteLine($"OS requested: Repeat mode {e.RepeatMode}");
                };

                Console.WriteLine("SMTC sample started.");
                Console.WriteLine("Optional: pass a cover image path as first argument.");
                Console.WriteLine("Keyboard controls:");
                Console.WriteLine("  Space = Toggle Play/Pause");
                Console.WriteLine("  N = Set next sample track metadata");
                Console.WriteLine("  C = Clear metadata/thumbnail");
                Console.WriteLine("  R = Toggle repeat mode Off/List");
                Console.WriteLine("  S = Toggle shuffle");
                Console.WriteLine("  Left/Right = Seek -/+ 10 seconds");
                Console.WriteLine("  Q or Esc = Quit");

                var playing = true;
                var counter = 1;
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                while (true)
                {
                    while (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(intercept: true).Key;
                        if (key == ConsoleKey.Spacebar)
                        {
                            playing = !playing;
                            if (playing)
                            {
                                smtc.Play();
                            }
                            else
                            {
                                smtc.Pause();
                            }
                        }
                        else if (key == ConsoleKey.N)
                        {
                            counter++;
                            smtc.SetMetadata(new SmtcMetadata
                            {
                                Type = MediaPlaybackType.Music,
                                Title = $"Sample Track {counter}",
                                Artist = "Sample Artist",
                                AlbumTitle = "Sample Album",
                                AlbumArtist = "Sample Artist",
                                TrackNumber = counter,
                                AlbumTrackCount = 10,
                                Genres = new[] { "Sample", "Demo" }
                            });
                            position = TimeSpan.Zero;
                            smtc.SetTimeline(position, duration);
                            Console.WriteLine($"Switched to track {counter}");
                        }
                        else if (key == ConsoleKey.C)
                        {
                            smtc.Clear();
                            smtc.ClearThumbnail();
                            Console.WriteLine("Cleared metadata and thumbnail");
                        }
                        else if (key == ConsoleKey.R)
                        {
                            smtc.RepeatMode = smtc.RepeatMode == MediaPlaybackAutoRepeatMode.None
                                ? MediaPlaybackAutoRepeatMode.List
                                : MediaPlaybackAutoRepeatMode.None;
                            Console.WriteLine($"Repeat mode: {smtc.RepeatMode}");
                        }
                        else if (key == ConsoleKey.S)
                        {
                            smtc.IsShuffleActive = !smtc.IsShuffleActive;
                            Console.WriteLine($"Shuffle: {(smtc.IsShuffleActive ? "On" : "Off")}");
                        }
                        else if (key == ConsoleKey.LeftArrow)
                        {
                            position = position - TimeSpan.FromSeconds(10);
                            if (position < TimeSpan.Zero)
                            {
                                position = TimeSpan.Zero;
                            }

                            smtc.SetTimeline(position, duration);
                            Console.WriteLine($"Seek: {position:mm\\:ss}");
                        }
                        else if (key == ConsoleKey.RightArrow)
                        {
                            position = position + TimeSpan.FromSeconds(10);
                            if (position > duration)
                            {
                                position = duration;
                            }

                            smtc.SetTimeline(position, duration);
                            Console.WriteLine($"Seek: {position:mm\\:ss}");
                        }
                        else if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
                        {
                            smtc.Close();
                            return;
                        }
                    }

                    if (stopwatch.ElapsedMilliseconds >= 1000)
                    {
                        stopwatch.Restart();
                        if (playing)
                        {
                            position += TimeSpan.FromSeconds(1);
                            if (position > duration)
                            {
                                position = duration;
                                playing = false;
                                smtc.Pause();
                            }

                            smtc.SetTimeline(position, duration);
                        }
                    }

                    System.Threading.Thread.Sleep(50);
                }
            }
        }
    }
}
