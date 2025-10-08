using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace visordeimagenes
{
    public partial class Form1 : Form
    {
        // Variables
        private List<FileInfo> listaImagenes = new List<FileInfo>();
        private int indiceImagenActual = -1;
        private Image imagenOriginal;

        public Form1()
        {
            InitializeComponent();
        }

        private void CargarImagenes(string rutaDirectorio)
        {
            listaImagenes.Clear();
            indiceImagenActual = -1;
            pictureBoxVisor.Image = null;

            try
            {
                DirectoryInfo di = new DirectoryInfo(rutaDirectorio);

                string[] extensiones = { "*.jpg", "*.png", "*.bmp", "*.jpeg" };
                List<FileInfo> archivosTemp = new List<FileInfo>();

                foreach (string ext in extensiones)
                {
                    archivosTemp.AddRange(di.GetFiles(ext, SearchOption.TopDirectoryOnly));
                }

                if (archivosTemp.Count > 0)
                {
                    // Ordenar alfabéticamente
                    archivosTemp.Sort((a, b) => a.Name.CompareTo(b.Name));

                    listaImagenes.AddRange(archivosTemp);
                    indiceImagenActual = 0;
                    MostrarImagenActual();
                }
                else
                {
                    MessageBox.Show("No se encontraron imágenes válidas en el directorio.", "Información");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el directorio: {ex.Message}", "Error");
            }
        }

        private void MostrarImagenActual()
        {
            if (indiceImagenActual >= 0 && indiceImagenActual < listaImagenes.Count)
            {
                FileInfo imagenInfo = listaImagenes[indiceImagenActual];
                string rutaCompleta = imagenInfo.FullName;

                // 1. Reinicia el objeto imagenOriginal (si existe) para asegurar que la nueva imagen no herede rotaciones.
                if (imagenOriginal != null)
                {
                    imagenOriginal.Dispose(); // Libera la imagen anterior de la memoria
                }

                // 2. Carga la nueva imagen
                using (var tempImg = Image.FromFile(rutaCompleta))
                {
                    imagenOriginal = new Bitmap(tempImg);
                }

                // 3. Muestra la imagen y actualiza la UI
                pictureBoxVisor.Image = imagenOriginal;

                // 4. actualiza las etiquetas
                lblNombreImagen.Text = imagenInfo.Name; 
                toolStripStatusLabel1.Text = rutaCompleta; 

                // 5. Reinicia el estado visual de los filtros (consistencia)
                escalaDeGrisesToolStripMenuItem.Checked = true;
            }
            else
            {
                pictureBoxVisor.Image = null;
                lblNombreImagen.Text = "No hay imagen cargada.";
                toolStripStatusLabel1.Text = "No hay imágenes cargadas.";
            }
        }

        private void AplicarModoTamaño(PictureBoxSizeMode modo)
        {
            pictureBoxVisor.SizeMode = modo;

            normalToolStripMenuItem.Checked = false;
            centrarToolStripMenuItem.Checked = false;
            ajustarToolStripMenuItem.Checked = false;
            zoomToolStripMenuItem.Checked = false;

            toolStripBtnNormal.Checked = false;
            toolStripBtnCentrada.Checked = false;
            toolStripBtnAjustar.Checked = false;
            toolStripBtnZoom.Checked = false;

            if (modo == PictureBoxSizeMode.Normal)
            {
                normalToolStripMenuItem.Checked = true;
                toolStripBtnNormal.Checked = true;
            } 
        }
        private void AplicarEscalaDeGrises()
        {
            if (imagenOriginal == null) return;

            // 1. Convertir la imagenOriginal a Bitmap para poder manipular los píxeles
            Bitmap bmp = new Bitmap(imagenOriginal);

            // 2. Iterar sobre todos los píxeles de la imagen
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color pixel = bmp.GetPixel(x, y);

                    // 3. Calcular el valor promedio (fórmula simple de escala de grises)
                    int promedio = (pixel.R + pixel.G + pixel.B) / 3;

                    // 4. Crear el nuevo color en escala de grises (R=G=B=promedio)
                    Color gris = Color.FromArgb(pixel.A, promedio, promedio, promedio);

                    // 5. Establecer el píxel en la nueva imagen
                    bmp.SetPixel(x, y, gris);
                }
            }

            // 6. Asignar el nuevo Bitmap al PictureBox (¡el filtro es temporal y no permanente!)
            pictureBoxVisor.Image = bmp;
            escalaDeGrisesToolStripMenuItem.Checked = true;
        }

        private void abrirCarpetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                CargarImagenes(folderBrowserDialog1.SelectedPath);
            }

        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (listaImagenes.Count > 0)
            {
                indiceImagenActual = (indiceImagenActual - 1 + listaImagenes.Count) % listaImagenes.Count;
                MostrarImagenActual();
            }
        }

        private void btnPrimero_Click(object sender, EventArgs e)
        {
            if (listaImagenes.Count > 0 && indiceImagenActual != 0)
            {
                indiceImagenActual = 0;
                MostrarImagenActual();
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (listaImagenes.Count > 0)
            {
                indiceImagenActual = (indiceImagenActual + 1) % listaImagenes.Count;
                MostrarImagenActual();
            }
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {
            if (listaImagenes.Count > 0 && indiceImagenActual != listaImagenes.Count - 1)
            {
                indiceImagenActual = listaImagenes.Count - 1;
                MostrarImagenActual();
            }

        }

        private void zoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.Zoom);

        }

        private void normalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.Zoom);

        }

        private void centrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.CenterImage);

        }

        private void ajustarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.StretchImage);

        }

        private void toolStripBtnNormal_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.Normal);

        }

        private void toolStripBtnCentrada_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.CenterImage);

        }

        private void toolStripBtnAjustar_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.StretchImage);

        }

        private void toolStripBtnZoom_Click(object sender, EventArgs e)
        {
            AplicarModoTamaño(PictureBoxSizeMode.Zoom);

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void escalaDeGrisesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AplicarEscalaDeGrises();

        }

        private void girar90ALaIzquierdaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imagenOriginal != null)
            {
                imagenOriginal.RotateFlip(RotateFlipType.Rotate270FlipNone);
                pictureBoxVisor.Refresh(); // Vuelve a dibujar la imagen rotada
            }
        }

        private void girar90ALaDerechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imagenOriginal != null)
            {
                imagenOriginal.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBoxVisor.Refresh();
            }
        }

        private void copiarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxVisor.Image != null)
            {
                Clipboard.SetImage(pictureBoxVisor.Image);
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxVisor.Image == null) return;

            saveFileDialog1.Filter = "Archivos JPEG (*.jpg)|*.jpg|Archivos PNG (*.png)|*.png|Archivos Bitmap (*.bmp)|*.bmp";
            saveFileDialog1.Title = "Guardar Imagen Modificada";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(saveFileDialog1.FileName).ToLower();

                    System.Drawing.Imaging.ImageFormat formato = System.Drawing.Imaging.ImageFormat.Jpeg;

                    if (extension == ".png")
                        formato = System.Drawing.Imaging.ImageFormat.Png;
                    else if (extension == ".bmp")
                        formato = System.Drawing.Imaging.ImageFormat.Bmp;

                    pictureBoxVisor.Image.Save(saveFileDialog1.FileName, formato);

                    MessageBox.Show("Imagen guardada correctamente.", "Éxito");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar la imagen: {ex.Message}", "Error");
                }
            }
        }

        private void contextRotar90Izq_Click(object sender, EventArgs e)
        {
            if (imagenOriginal != null)
            {
                imagenOriginal.RotateFlip(RotateFlipType.Rotate270FlipNone);
                pictureBoxVisor.Refresh(); 
            }
        }

        private void contextRotar90Der_Click(object sender, EventArgs e)
        {
            if (imagenOriginal != null)
            {
                imagenOriginal.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBoxVisor.Refresh();
            }
        }

        private void contextCopiar_Click(object sender, EventArgs e)
        {
            if (pictureBoxVisor.Image != null)
            {
                Clipboard.SetImage(pictureBoxVisor.Image);
            }
        }

        private void toolStripBtnEscalaGrises_Click(object sender, EventArgs e)
        {
            AplicarEscalaDeGrises();

        }
    }
}


