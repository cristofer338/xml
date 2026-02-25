using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace xml
{
    public partial class Form1 : Form
    {
        private List<string[]> xmlData;
        private string[] headers;
        private string currentFilePath;
        private string rutaArchivo;

        public Form1()
        {
            InitializeComponent();
            dataGridView1.VirtualMode = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.CellValueNeeded += dataGridView1_CellValueNeeded;
        }
        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (xmlData != null && e.RowIndex < xmlData.Count)
            {
                var row = xmlData[e.RowIndex];
                if (e.ColumnIndex < row.Length)
                {
                    e.Value = row[e.ColumnIndex];
                }
            }
        }
        private void CargarXML(string rutaArchivo)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var doc = new System.Xml.XmlDocument();
                doc.Load(rutaArchivo);

                // Seleccionamos todas las filas
                var rowNodes = doc.SelectNodes("/Root/Row");
                if (rowNodes == null || rowNodes.Count == 0)
                {
                    MessageBox.Show("El archivo XML no contiene filas.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Headers: nombres de las etiquetas de la primera fila
                headers = rowNodes[0].ChildNodes.Cast<System.Xml.XmlNode>()
                                .Select(n => n.Name)
                                .ToArray();

                // Leer todas las filas
                xmlData = new List<string[]>();
                foreach (System.Xml.XmlNode row in rowNodes)
                {
                    string[] values = row.ChildNodes.Cast<System.Xml.XmlNode>()
                                        .Select(n => n.InnerText)
                                        .ToArray();
                    xmlData.Add(values);
                }

                // Configurar DataGridView
                dataGridView1.Columns.Clear();
                foreach (var h in headers)
                    dataGridView1.Columns.Add(h, h);

                dataGridView1.RowCount = xmlData.Count;
                dataGridView1.Refresh();

                MessageBox.Show($"Se cargaron {xmlData.Count} registros correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar XML: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }


        private void GuardarXML(string rutaArchivo)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                using (var writer = System.Xml.XmlWriter.Create(rutaArchivo, new System.Xml.XmlWriterSettings { Indent = true }))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Root"); // nodo raíz

                    foreach (var row in xmlData)
                    {
                        writer.WriteStartElement("Row");
                        for (int i = 0; i < row.Length; i++)
                        {
                            string columnName = headers != null && i < headers.Length ? headers[i] : $"Column{i + 1}";
                            writer.WriteElementString(columnName, row[i]);
                        }
                        writer.WriteEndElement(); // Row
                    }

                    writer.WriteEndElement(); // Root
                    writer.WriteEndDocument();
                }

                MessageBox.Show($"Archivo XML guardado correctamente en:\n{rutaArchivo}", "Guardado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo XML: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_LoadFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos XML|*.xml|Todos los archivos|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaArchivo = ofd.FileName;
                    CargarXML(rutaArchivo);
                }
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (xmlData == null || xmlData.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivos XML|*.xml|Todos los archivos|*.*";
                sfd.FileName = Path.GetFileNameWithoutExtension(rutaArchivo ?? "export") + "_modificado.xml";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    rutaArchivo = sfd.FileName;
                    GuardarXML(rutaArchivo);
                }
            }
        }

     
    }
}
