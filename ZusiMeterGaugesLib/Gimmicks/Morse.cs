using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ZusiMeterGaugesLib.Gimmicks
{
    public class Morse : INotifyPropertyChanged
    {
        // Prosigns
        public const string Attention = "{KA}";
        public const string Break = "{BT}";
        public const string Out = "{AR}";
        public const string Verified = "{VE}";
        public const string EndOfWork = "{SK}";
        public const string SOS = "{SOS}";
        public const string Correction = "{HH}";

        private static readonly Dictionary<string, string> _morseCodeTable = new()
        {
            { "A", ".-" },
            { "B", "-..." },
            { "C", "-.-." },
            { "D", "-.." },
            { "E", "." },
            { "F", "..-." },
            { "G", "--." },
            { "H", "...." },
            { "I", ".." },
            { "J", ".---" },
            { "K", "-.-" },
            { "L", ".-.." },
            { "M", "--" },
            { "N", "-." },
            { "O", "---" },
            { "P", ".--." },
            { "Q", "--.-" },
            { "R", ".-." },
            { "S", "..." },
            { "T", "-" },
            { "U", "..-" },
            { "V", "...-" },
            { "W", ".--" },
            { "X", "-..-" },
            { "Y", "-.--" },
            { "Z", "--.." },
            { "1", ".----" },
            { "2", "..---" },
            { "3", "...--" },
            { "4", "....-" },
            { "5", "....." },
            { "6", "-...." },
            { "7", "--..." },
            { "8", "---.." },
            { "9", "----." },
            { "0", "-----" },
            { "À", ".--.-" },
            { "Å", ".--.-" },
            { "Ä", ".-.-" },
            { "È", ".-..-" },
            { "É", "..-.." },
            { "Ö", "---." },
            { "Ü", "..--" },
            { "ß", "...--.." },
            { "CH", "----" },
            { "Ñ", "--.--" },
            { ".", ".-.-.-" },
            { ",", "--..--" },
            { ":", "---..." },
            { ";", "-.-.-." },
            { "?", "..--.." },
            { "!", "-.-.--" },
            { "-", "-....-" },
            { "_", "..--.-" },
            { "(", "-.--." },
            { ")", "-.--.-" },
            { "'", ".----." },
            { "\"", ".-..-." },
            { "=", "-...-" },
            { "+", ".-.-." },
            { "/", "-..-." },
            { "@", ".--.-." },
            { Attention, "-.-.-" },
            { Break, "-...-" },
            { Out, ".-.-." },
            { Verified, "...-." },
            { EndOfWork, "...-.-" },
            { SOS, "...---..." },
            { Correction, "........" }
        };

        private static readonly string _dah = "... ";
        private static readonly string _dit = ". ";
        private static readonly string _letterSpace = "  ";
        private static readonly string _wordSpace = "      ";

        private readonly Timer _timer;
        private readonly StringBuilder _sequence = new();
        private string _morseCode;
        private int _position;
        private int _bpm;
        private bool _edge;

        public int BpM
        {
            get => _bpm;
            set => SetBpM(value);
        }

        public bool Edge
        {
            get => _edge;
            set
            {
                if (_edge != value)
                {
                    _edge = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Edge"));
                }
            }
        }

        public event EventHandler Sent;
        public event PropertyChangedEventHandler PropertyChanged;

        public Morse()
        {
            _timer = new() { AutoReset = true };
            _timer.Elapsed += Timer_Elapsed;
            SetBpM(1);
        }

        public void AppendLetter(string letter)
        {
            string ltr = letter.ToUpper();
            if (!_morseCodeTable.ContainsKey(ltr))
            {
                throw new ArgumentException($"Morse code for '{letter}' is unknwon");
            }

            string s = _morseCodeTable[ltr];

            if (_sequence.Length > 0)
            {
                _sequence.Append(_letterSpace);
            }

            if (s == " ")
            {
                _sequence.Append(_wordSpace);
            }
            else
            {
                foreach (char c in s)
                {
                    if (c == '.')
                    {
                        _sequence.Append(_dit);
                    }
                    else if (c == '-')
                    {
                        _sequence.Append(_dah);
                    }
                }
            }
        }

        public void AppendText(string s)
        {
            List<string> letters = new();

            using StringReader sr = new(s);

            while (true)
            {
                string letter;

                int c = sr.Read();
                if (c <= 0)
                    break;

                if (c == ' ')
                {
                    letter = " ";
                }
                else if (c == '{')
                {
                    StringBuilder sb = new("{");
                    while (true)
                    {
                        c = sr.Read();
                        if (c == -1)
                        {
                            throw new ArgumentException("Missing '}' in morse signal");
                        }

                        sb.Append((char)c);
                        if (c == '}')
                        {
                            break;
                        }
                    }

                    letter = sb.ToString();
                }
                else
                {
                    letter = $"{(char)c}";
                }

                letters.Add(letter);
            };

            letters.ForEach((l) => AppendLetter(l));
        }

        public void Cancel()
        {
            _timer.Stop();
            Edge = false;
        }

        public void ClearText()
        {
            Cancel();
            _sequence.Clear();
        }

        public void Send()
        {
            if (_sequence.Length > 0)
            {
                _morseCode = _sequence.ToString();
                _position = 0;
                _timer.Start();
            }
        }

        private void SetBpM(int value)
        {
            if (value != _bpm)
            {
                _bpm = value;

                // 1 BpM = 50 dits/Minute
                double dit = 6000 / (value * 5);
                if (dit >= 1)
                {
                    Cancel();
                    _timer.Interval = dit;
                }

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("BpM"));
            }
        }

        private void OnSent()
        {
            Sent?.Invoke(this, EventArgs.Empty);
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_position >= _morseCode.Length)
            {
                _timer.Stop();
                Edge = false;
                OnSent();
            }
            else
            {
                Edge = _morseCode[_position++] == '.';
            }
        }
    }
}
