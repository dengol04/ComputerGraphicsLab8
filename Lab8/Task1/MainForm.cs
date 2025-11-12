using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PlatonicSolids
{
    public partial class MainForm : Form
    {
        private List<Polyhedron> polyhedrons = new List<Polyhedron>();
        private string projectionType = "Perspective";
        private double rotationX = 0.2, rotationY = 0.2, rotationZ = 0;
        private double scale = 1.0;
        private Vector3 translation = new Vector3(0, 0, 0);
        private double[,] zBuffer;
        private Bitmap bitmap;
        private Timer timer;
        private HashSet<Keys> pressedKeys = new HashSet<Keys>();

        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            polyhedrons.Add(Polyhedron.CreateHexahedron());

            this.KeyDown += MainForm_KeyDown;
            this.KeyUp += MainForm_KeyUp;

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e) => pressedKeys.Add(e.KeyCode);
        private void MainForm_KeyUp(object sender, KeyEventArgs e) => pressedKeys.Remove(e.KeyCode);
        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateScene();
            this.Invalidate();
        }

        private void UpdateScene()
        {
            double rotationStep = 0.2;
            double translationStep = 8;
            double scaleStep = 1.05;

            foreach (var key in pressedKeys)
            {
                switch (key)
                {
                    case Keys.W: rotationX -= rotationStep; break;
                    case Keys.S: rotationX += rotationStep; break;
                    case Keys.A: rotationY -= rotationStep; break;
                    case Keys.D: rotationY += rotationStep; break;
                    case Keys.Q: rotationZ -= rotationStep; break;
                    case Keys.E: rotationZ += rotationStep; break;
                    case Keys.Up: translation = Translate(translation, new Vector3(0, translationStep, 0)); break;
                    case Keys.Down: translation = Translate(translation, new Vector3(0, -translationStep, 0)); break;
                    case Keys.Left: translation = Translate(translation, new Vector3(-translationStep, 0, 0)); break;
                    case Keys.Right: translation = Translate(translation, new Vector3(translationStep, 0, 0)); break;
                    case Keys.Oemplus: case Keys.Add: scale *= scaleStep; break;
                    case Keys.OemMinus: case Keys.Subtract: scale /= scaleStep; break;
                }
            }
        }

        #region 

        private void InitializeBuffers()
        {
            if (bitmap == null || bitmap.Width != ClientSize.Width || bitmap.Height != ClientSize.Height)
            {
                if (ClientSize.Width > 0 && ClientSize.Height > 0)
                {
                    bitmap = new Bitmap(ClientSize.Width, ClientSize.Height, PixelFormat.Format32bppArgb);
                    zBuffer = new double[ClientSize.Width, ClientSize.Height];
                }
            }
            if (zBuffer == null) return;
            Array.Clear(zBuffer, 0, zBuffer.Length); 
            for (int i = 0; i < zBuffer.GetLength(0); i++)
                for (int j = 0; j < zBuffer.GetLength(1); j++)
                    zBuffer[i, j] = double.PositiveInfinity;
        }

        private void MainForm_Paint(object sender, PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            InitializeBuffers();
            if (bitmap == null) return;

            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var bitmapData = bitmap.LockBits(rect, ImageLockMode.WriteOnly, bitmap.PixelFormat);

            int byteCount = bitmapData.Stride * bitmap.Height;
            byte[] pixels = new byte[byteCount];
            Array.Clear(pixels, 0, pixels.Length);

            double baseScale = Math.Min(ClientSize.Width, ClientSize.Height) / 5.0;
            foreach (var polyhedron in polyhedrons)
            {
                var transformedVertices = new List<Vector3>();
                foreach (var v in polyhedron.Vertices)
                {
                    Vector3 temp = v;
                    temp = Scale(temp, new Vector3(baseScale * scale, baseScale * scale, baseScale * scale));
                    temp = RotateX(temp, rotationX); temp = RotateY(temp, rotationY); temp = RotateZ(temp, rotationZ);
                    temp = Translate(temp, translation);
                    transformedVertices.Add(temp);
                }
                foreach (var polygon in polyhedron.Polygons)
                {
                    var polygonVertices = new Vector3[polygon.Indices.Length];
                    for (int i = 0; i < polygon.Indices.Length; i++)
                        polygonVertices[i] = transformedVertices[polygon.Indices[i]];


                    if (polygonVertices.Length >= 3)
                    {
                        FillPolygon(new[] { polygonVertices[0], polygonVertices[1], polygonVertices[2] }, polygon.Color, pixels, bitmapData);
                    }
                    if (polygonVertices.Length >= 4)
                    {
                        FillPolygon(new[] { polygonVertices[0], polygonVertices[2], polygonVertices[3] }, polygon.Color, pixels, bitmapData);
                    }
                    if (polygonVertices.Length == 5)
                    {
                        FillPolygon(new[] { polygonVertices[0], polygonVertices[3], polygonVertices[4] }, polygon.Color, pixels, bitmapData);
                    }
                }
            }

            Marshal.Copy(pixels, 0, bitmapData.Scan0, pixels.Length);
            bitmap.UnlockBits(bitmapData);

            e.Graphics.DrawImage(bitmap, 0, 0);
        }

        private void FillPolygon(Vector3[] vertices, Color color, byte[] pixelBuffer, BitmapData bitmapData)
        {
            if (vertices.Length != 3) return;

            PointF[] projectedPoints = { Project(vertices[0]), Project(vertices[1]), Project(vertices[2]) };
            int minX = (int)Math.Max(0, Math.Floor(Math.Min(projectedPoints[0].X, Math.Min(projectedPoints[1].X, projectedPoints[2].X))));
            int maxX = (int)Math.Min(bitmap.Width - 1, Math.Ceiling(Math.Max(projectedPoints[0].X, Math.Max(projectedPoints[1].X, projectedPoints[2].X))));
            int minY = (int)Math.Max(0, Math.Floor(Math.Min(projectedPoints[0].Y, Math.Min(projectedPoints[1].Y, projectedPoints[2].Y))));
            int maxY = (int)Math.Min(bitmap.Height - 1, Math.Ceiling(Math.Max(projectedPoints[0].Y, Math.Max(projectedPoints[1].Y, projectedPoints[2].Y))));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    var barycentric = GetBarycentricCoords(projectedPoints, new PointF(x, y));
                    if (barycentric.w1 >= 0 && barycentric.w2 >= 0 && barycentric.w3 >= 0)
                    {
                        double z = barycentric.w1 * vertices[0].Z + barycentric.w2 * vertices[1].Z + barycentric.w3 * vertices[2].Z;
                        if (z < zBuffer[x, y])
                        {
                            zBuffer[x, y] = z;
                            int index = y * bitmapData.Stride + x * 4;
                            pixelBuffer[index] = color.B;
                            pixelBuffer[index + 1] = color.G;
                            pixelBuffer[index + 2] = color.R;
                            pixelBuffer[index + 3] = color.A;
                        }
                    }
                }
            }
        }
        #endregion

        #region 
        private Vector3 Translate(Vector3 v, Vector3 t) => new Vector3(v.X + t.X, v.Y + t.Y, v.Z + t.Z);
        private Vector3 Scale(Vector3 v, Vector3 s) => new Vector3(v.X * s.X, v.Y * s.Y, v.Z * s.Z);
        private Vector3 RotateX(Vector3 v, double angle) { double c = Math.Cos(angle), s = Math.Sin(angle); return new Vector3(v.X, v.Y * c - v.Z * s, v.Y * s + v.Z * c); }
        private Vector3 RotateY(Vector3 v, double angle) { double c = Math.Cos(angle), s = Math.Sin(angle); return new Vector3(v.X * c + v.Z * s, v.Y, -v.X * s + v.Z * c); }
        private Vector3 RotateZ(Vector3 v, double angle) { double c = Math.Cos(angle), s = Math.Sin(angle); return new Vector3(v.X * c - v.Y * s, v.X * s + v.Y * c, v.Z); }
        private void TranslateObject(Polyhedron p, Vector3 t) { for (int i = 0; i < p.Vertices.Count; i++) p.Vertices[i] = Translate(p.Vertices[i], t); }
        private PointF Project(Vector3 v)
        {
            double x, y;
            if (projectionType == "Perspective") { double d = 8, f = d / (d - v.Z / 100); x = v.X * f + ClientSize.Width / 2; y = -v.Y * f + ClientSize.Height / 2; }
            else { x = v.X + ClientSize.Width / 2; y = -v.Y + ClientSize.Height / 2; }
            return new PointF((float)x, (float)y);
        }
        private (double w1, double w2, double w3) GetBarycentricCoords(PointF[] t, PointF p)
        {
            float d = (t[1].Y - t[2].Y) * (t[0].X - t[2].X) + (t[2].X - t[1].X) * (t[0].Y - t[2].Y);
            if (Math.Abs(d) < 1e-9) return (-1, -1, -1);
            float w1 = ((t[1].Y - t[2].Y) * (p.X - t[2].X) + (t[2].X - t[1].X) * (p.Y - t[2].Y)) / d;
            float w2 = ((t[2].Y - t[0].Y) * (p.X - t[2].X) + (t[0].X - t[2].X) * (p.Y - t[2].Y)) / d;
            return (w1, w2, 1 - w1 - w2);
        }
        #endregion

        #region Обработчики событий меню

        private void AddFigureToScene(Polyhedron figure)
        {
            double offsetX = random.NextDouble() * 4 - 2; 
            double offsetY = random.NextDouble() * 4 - 2;
            double offsetZ = random.NextDouble() * 4 - 2;

            TranslateObject(figure, new Vector3(offsetX, offsetY, offsetZ));

            polyhedrons.Add(figure);
        }

        private void tetrahedronToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFigureToScene(Polyhedron.CreateTetrahedron());
        }

        private void hexahedronToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFigureToScene(Polyhedron.CreateHexahedron());
        }

        private void octahedronToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFigureToScene(Polyhedron.CreateOctahedron());
        }

        private void icosahedronToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFigureToScene(Polyhedron.CreateIcosahedron());
        }

        private void dodecahedronToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddFigureToScene(Polyhedron.CreateDodecahedron());
        }

        protected override void OnResize(EventArgs e) { base.OnResize(e); this.Invalidate(); }
        private void perspectiveToolStripMenuItem_Click(object sender, EventArgs e) { projectionType = "Perspective"; perspectiveToolStripMenuItem.Checked = true; axonometricToolStripMenuItem.Checked = false; }
        private void axonometricToolStripMenuItem_Click(object sender, EventArgs e) { projectionType = "Axonometric"; perspectiveToolStripMenuItem.Checked = false; axonometricToolStripMenuItem.Checked = true; }
        private void openToolStripMenuItem_Click(object sender, EventArgs e) { using (var o = new OpenFileDialog { Filter = "OBJ Files (*.obj)|*.obj|All Files (*.*)|*.*" }) if (o.ShowDialog() == DialogResult.OK) try { polyhedrons.Clear(); polyhedrons.Add(ObjFileHandler.LoadFromObj(o.FileName)); } catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); } }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e) { if (polyhedrons.Count == 0) { MessageBox.Show("Нет модели."); return; } using (var s = new SaveFileDialog { Filter = "OBJ Files (*.obj)|*.obj", FileName = "polyhedron.obj" }) if (s.ShowDialog() == DialogResult.OK) try { ObjFileHandler.SaveToObj(polyhedrons[0], s.FileName); MessageBox.Show("Успех."); } catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); } }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }

        private void tetrahedronToolStripMenuItem_Click(object sender, EventArgs e) { polyhedrons.Clear(); polyhedrons.Add(Polyhedron.CreateTetrahedron()); }
        private void hexahedronToolStripMenuItem_Click(object sender, EventArgs e) { polyhedrons.Clear(); polyhedrons.Add(Polyhedron.CreateHexahedron()); }
        private void octahedronToolStripMenuItem_Click(object sender, EventArgs e) { polyhedrons.Clear(); polyhedrons.Add(Polyhedron.CreateOctahedron()); }
        private void icosahedronToolStripMenuItem_Click(object sender, EventArgs e) { polyhedrons.Clear(); polyhedrons.Add(Polyhedron.CreateIcosahedron()); }
        private void dodecahedronToolStripMenuItem_Click(object sender, EventArgs e) { polyhedrons.Clear(); polyhedrons.Add(Polyhedron.CreateDodecahedron()); }

        #endregion
    }
}