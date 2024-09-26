using Sovoma;
using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace ZusiMeterGaugesLib.Common
{
    public class ZMLReadDocumentEventArgs : EventArgs
    {
        public XElement Layout { get; private set; }
        public XNamespace Namespace { get; private set; }

        public ZMLReadDocumentEventArgs(XNamespace ns, XElement xlayout)
        {
            Namespace = ns;
            Layout = xlayout;
        }
    }

    public delegate void ZMLReadDocumentEventHandler(object sender, ZMLReadDocumentEventArgs e);

    public class ZMLSaveDocumentEventArgs : EventArgs
    {
        public XmlWriter Writer { get; private set; }

        public ZMLSaveDocumentEventArgs(XmlWriter writer)
        {
            Writer = writer;
        }
    }

    public delegate void ZMLSaveDocumentEventHandler(object sender, ZMLSaveDocumentEventArgs e);


    public class ZMLFile
    {
        private const float ZML_VERSION = 1.3f;

        private static XmlReaderSettings _defaultReaderSettings = null;

        private Encoding _encoding;// = Encoding.GetEncoding("ISO-8859-1");
        private readonly string _filename;

        public static XmlReaderSettings DefaultReaderSettings
        {
            get
            {
                if (_defaultReaderSettings is null)
                {
                    XmlReaderSettings xrs = new()
                    {
                        ValidationType = ValidationType.Schema
                    };
                    xrs.Schemas.Add(null, "zusimeter.xsd"); // **HLI
                    xrs.ValidationType = ValidationType.Schema;   // **HLI
                    xrs.ValidationFlags |= XmlSchemaValidationFlags.ProcessSchemaLocation;
                    xrs.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
                    xrs.ValidationEventHandler += (s, e) =>
                    {
                        throw new Exception(e.Message);
                    };

#if false
                    using Stream schemaStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ZusiMeterGaugesLib.Resources.zusimeter.xsd");
                    using XmlReader schemaReader = XmlReader.Create(schemaStream);
                    xrs.Schemas.Add(null, schemaReader);
#endif

                    _defaultReaderSettings = xrs;
                }

                return _defaultReaderSettings;
            }
        }

        public Encoding Encoding
        {
            get { return _encoding; }
            set { _encoding = value; }
        }

        public string Filename { get { return _filename; } }

        //public string Path { get { return _path; } }

        public event EventHandler ParseCompleted;

        public event ZMLReadDocumentEventHandler ParseDocument;

        public event ZMLSaveDocumentEventHandler SaveDocument;

        //---------------------------------------------------------------------
        protected static void WriteDefaultComment(XmlWriter writer)
        {
#if false
            writer.WriteComment(string.Format(" Diese Datei wurde maschinell erstellt\nTool:\tZDACreator V{0}\nDatum:\t{1} {2}\n",
                AsmInfo.Version.ToString(2),
                DateTime.Now.ToShortDateString(),
                DateTime.Now.ToShortTimeString()));
#endif
        }

        //---------------------------------------------------------------------
        public ZMLFile(string filename)
        {
            _filename = filename;
        }

        //---------------------------------------------------------------------
        public void Parse()
        {
            XmlReaderSettings xrs = DefaultReaderSettings;

            try
            {
                using (FileStream fs = new(_filename, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
#if false
                    using StreamReader sr = new(fs);
                    using StringReader strr = new(sr.ReadToEnd().Replace("xsi:noNamespaceSchemaLocation=\"zusimeter.xsd\"", ""));
                    XDocument xdoc = XDocument.Load(XmlReader.Create(strr, xrs));
#else
                    XDocument xdoc = XDocument.Load(XmlReader.Create(fs, xrs));
#endif
                    XElement xroot = xdoc.Root;
                    XElement xlayout = xroot.Element("Layout");
                    OnParseDocument(xroot.Name.Namespace, xlayout);
                }

                OnParseCompleted();
            }
            catch (Exception ex)
            {
                if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                {
                    string msg = $"Die Layoutdatei\n{_filename}\nist beschädigt und kann nicht verwendet werden.\n\nInfo: {ex.Message}";
                    Xceed.Wpf.Toolkit.MessageBox.Show(msg, "Beschädigte Layoutdatei", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        //---------------------------------------------------------------------
        public void Save()
        {
            CreateOriginal();
            CreateBackup();

            XmlWriterSettings xmlWriterSettings = new()
            {
                Indent = true,
                OmitXmlDeclaration = false
            };
            if (_encoding is not null)
                xmlWriterSettings.Encoding = _encoding;

            using XmlWriter writer = XmlWriter.Create(_filename, xmlWriterSettings);
            writer.WriteStartDocument(false);

            WriteDefaultComment(writer);

            writer.WriteStartElement("ZusiMeter");
            writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
            writer.WriteAttributeString("xsi", "noNamespaceSchemaLocation", null, "zusimeter.xsd");
            writer.WriteAttributeFloat("version", ZML_VERSION, 1);

            writer.WriteStartElement("Layout");
            writer.WriteAttributeFloat("version", ZML_VERSION, 1);

            OnSaveDocument(writer);

            writer.WriteEndElement();   // Layout
            writer.WriteEndElement();   // ZusiMeter
            writer.WriteEndDocument();
        }

        //---------------------------------------------------------------------
        private void CreateBackup()
        {
            if (File.Exists(_filename))
            {
                string ext = Path.GetExtension(_filename);
                ext = ext.Insert(ext.StartsWith(".") ? 1 : 0, "~");
                string bak = Path.ChangeExtension(_filename, ext);
                if (File.Exists(bak))
                {
                    File.Delete(bak);
                }
                if (File.Exists(_filename))
                {
                    File.Move(_filename, bak);
                }
            }
        }

        //---------------------------------------------------------------------
        private void CreateOriginal()
        {
            if (File.Exists(_filename))
            {
                string org = _filename + ".org";
                if (!File.Exists(org))
                {
                    File.Copy(_filename, org);
                }
            }
        }

        //---------------------------------------------------------------------
        private void OnParseCompleted()
        {
            ParseCompleted?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void OnParseDocument(XNamespace ns, XElement xlayout)
        {
            ParseDocument?.Invoke(this, new ZMLReadDocumentEventArgs(ns, xlayout));
        }

        //---------------------------------------------------------------------
        private void OnSaveDocument(XmlWriter writer)
        {
            SaveDocument?.Invoke(this, new ZMLSaveDocumentEventArgs(writer));
        }
    }
}
