using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace PlatonicSolids
{
    public partial class MainForm : Form
    {
        private Polyhedron currentPolyhedron;
        private string projectionType = "Perspective";
        private const double ROTATION_ANGLE_STEP = 0.05;

        private double totalRotationX = 0;
        private double totalRotationY = 0;

        private Vector3 viewVector = new Vector3(0, 0, 1);

        public MainForm()
        {
            InitializeComponent();
            currentPolyhedron = Polyhedron.CreateTetrahedron();
            this.DoubleBuffered = true;

            Timer rotationTimer = new Timer();
            rotationTimer.Interval = 30;
            rotationTimer.Tick += RotationTimer_Tick;
            rotationTimer.Start();

            perspectiveToolStripMenuItem.Checked = true;
            axonometricToolStripMenuItem.Checked = false;
        }

        private void RotationTimer_Tick(object sender, EventArgs e)
        {
            totalRotationX += ROTATION_ANGLE_STEP;
            totalRotationY += ROTATION_ANGLE_STEP;
            this.Invalidate();
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.Black);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (currentPolyhedron == null) return;

            int width = ClientSize.Width;
            int height = ClientSize.Height;
            double scale = Math.Min(width, height) / 5;

            Vector3[] rotatedVertices = new Vector3[currentPolyhedron.Vertices.Count];
            for (int i = 0; i < currentPolyhedron.Vertices.Count; i++)
            {
                Vector3 v = currentPolyhedron.Vertices[i];
                v = RotateX(v, totalRotationX);
                v = RotateY(v, totalRotationY);
                rotatedVertices[i] = v;
            }

            for (int i = 0; i < currentPolyhedron.Polygons.Count; i++)
            {
                var polygon = currentPolyhedron.Polygons[i];
                Vector3 normal = currentPolyhedron.Normals[i];

                normal = RotateX(normal, totalRotationX);
                normal = RotateY(normal, totalRotationY);

                bool isFrontFacing = false;

                if (projectionType == "Perspective")
                {
                    Vector3 faceVertex = rotatedVertices[polygon.Indices[0]];
                    Vector3 cameraPosition = new Vector3(0, 0, 5);
                    Vector3 viewRay = cameraPosition - faceVertex;
                    isFrontFacing = normal.Dot(viewRay) > 0;
                }
                else
                {
                    isFrontFacing = normal.Dot(viewVector) > 0;
                }

                if (!isFrontFacing)
                {
                    continue;
                }

                PointF[] points = new PointF[polygon.Indices.Length];
                for (int j = 0; j < polygon.Indices.Length; j++)
                {
                    Vector3 v = rotatedVertices[polygon.Indices[j]];

                    PointF p;
                    if (projectionType == "Perspective")
                    {
                        p = ProjectPerspective(v, width, height, scale);
                    }
                    else
                    {
                        p = ProjectAxonometric(v, width, height, scale);
                    }
                    points[j] = p;
                }

                g.FillPolygon(Brushes.DarkSlateGray, points);
                g.DrawPolygon(Pens.White, points);
            }
        }

        private Vector3 RotateX(Vector3 v, double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new Vector3(v.X, v.Y * cos - v.Z * sin, v.Y * sin + v.Z * cos);
        }

        private Vector3 RotateY(Vector3 v, double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new Vector3(v.X * cos + v.Z * sin, v.Y, -v.X * sin + v.Z * cos);
        }

        private PointF ProjectPerspective(Vector3 v, int width, int height, double scale)
        {
            double distance = 5.0;
            double z_prime = distance / (distance - v.Z);
            float x = (float)(v.X * z_prime * scale + width / 2);
            float y = (float)(-v.Y * z_prime * scale + height / 2);
            return new PointF(x, y);
        }

        private PointF ProjectAxonometric(Vector3 v, int width, int height, double scale)
        {
            double angleX = Math.PI / 4;
            double angleY = Math.PI / 4;

            float x = (float)((v.X * Math.Cos(angleX) + v.Z * Math.Sin(angleX)) * scale + width / 2);
            float y = (float)((v.Y * Math.Cos(angleY) - v.Z * Math.Sin(angleY)) * scale + height / 2);
            return new PointF(x, y);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            double step = 0.1;

            if (projectionType == "Axonometric")
            {
                Vector3 newViewVector = viewVector;
                bool changed = false;

                if (keyData == Keys.Up) { newViewVector = new Vector3(viewVector.X, viewVector.Y + step, viewVector.Z); changed = true; }
                else if (keyData == Keys.Down) { newViewVector = new Vector3(viewVector.X, viewVector.Y - step, viewVector.Z); changed = true; }
                else if (keyData == Keys.Left) { newViewVector = new Vector3(viewVector.X - step, viewVector.Y, viewVector.Z); changed = true; }
                else if (keyData == Keys.Right) { newViewVector = new Vector3(viewVector.X + step, viewVector.Y, viewVector.Z); changed = true; }
                else if (keyData == Keys.Oemplus) { newViewVector = new Vector3(viewVector.X, viewVector.Y, viewVector.Z + step); changed = true; }
                else if (keyData == Keys.OemMinus) { newViewVector = new Vector3(viewVector.X, viewVector.Y, viewVector.Z - step); changed = true; }

                if (changed)
                {
                    viewVector = newViewVector.Normalize();
                    this.Invalidate();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void perspectiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            projectionType = "Perspective";
            perspectiveToolStripMenuItem.Checked = true;
            axonometricToolStripMenuItem.Checked = false;
            this.Invalidate();
        }

        private void axonometricToolStripMenuItem_Click(object sender, EventArgs e)
        {
            projectionType = "Axonometric";
            perspectiveToolStripMenuItem.Checked = false;
            axonometricToolStripMenuItem.Checked = true;
            this.Invalidate();
        }

        private void tetrahedronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPolyhedron = Polyhedron.CreateTetrahedron();
            this.Invalidate();
        }

        private void hexahedronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPolyhedron = Polyhedron.CreateHexahedron();
            this.Invalidate();
        }

        private void octahedronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPolyhedron = Polyhedron.CreateOctahedron();
            this.Invalidate();
        }

        private void icosahedronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPolyhedron = Polyhedron.CreateIcosahedron();
            this.Invalidate();
        }

        private void dodecahedronToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentPolyhedron = Polyhedron.CreateDodecahedron();
            this.Invalidate();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "OBJ Files (*.obj)|*.obj|All Files (*.*)|*.*";
                openFileDialog.Title = "Open Polyhedron Model (OBJ)";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentPolyhedron = ObjFileHandler.LoadFromObj(openFileDialog.FileName);
                        this.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при загрузке модели: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentPolyhedron == null)
            {
                MessageBox.Show("Нет модели многогранника для сохранения.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "OBJ Files (*.obj)|*.obj|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save Polyhedron Model (OBJ)";
                saveFileDialog.FileName = "polyhedron.obj";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ObjFileHandler.SaveToObj(currentPolyhedron, saveFileDialog.FileName);
                        MessageBox.Show("Модель успешно сохранена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении модели: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}