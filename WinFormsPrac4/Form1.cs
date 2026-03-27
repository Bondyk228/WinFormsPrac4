namespace WinFormsPrac4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            // Получаем объект Graphics для рисования
            Graphics g = e.Graphics;

            // Включаем сглаживание, чтобы линии были красивыми, а не пиксельными ступеньками
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // --- 1. НАСТРОЙКА РАЗНЫХ КАРАНДАШЕЙ (PENS) ---
            // Толстый коричневый карандаш
            Pen thickBrownPen = new Pen(Color.SaddleBrown, 6);
            // Тонкий зеленый карандаш
            Pen greenPen = new Pen(Color.ForestGreen, 3);
            // Красный карандаш средней толщины
            Pen redPen = new Pen(Color.Firebrick, 4);
            // Синий пунктирный карандаш
            Pen dashedBluePen = new Pen(Color.CornflowerBlue, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            // --- 2. ПРЯМОУГОЛЬНИК (DrawRectangle) ---
            // Рисуем основание домика
            g.DrawRectangle(thickBrownPen, 100, 200, 150, 100);

            // --- 3. МНОГОУГОЛЬНИК (DrawPolygon) ---
            // Задаем точки для крыши домика и рисуем её
            Point[] roofPoints = {
        new Point(80, 200),   // Левый нижний угол крыши
        new Point(175, 120),  // Верхушка
        new Point(270, 200)   // Правый нижний угол
    };
            g.DrawPolygon(redPen, roofPoints);

            // --- 4. ЭЛЛИПС (DrawEllipse) ---
            // Рисуем солнце оранжевым цветом
            Pen sunPen = new Pen(Color.Orange, 4);
            g.DrawEllipse(sunPen, 350, 50, 80, 80);

            // Рисуем облако пунктирным карандашом
            g.DrawEllipse(dashedBluePen, 100, 40, 130, 50);
            g.DrawEllipse(dashedBluePen, 160, 60, 100, 40);

            // --- 5. ЛИНИЯ (DrawLine) ---
            // Рисуем ствол дерева
            g.DrawLine(thickBrownPen, 400, 300, 400, 180);

            // Добавим крону дерева (снова эллипс, чтобы завершить композицию)
            g.DrawEllipse(greenPen, 340, 120, 120, 90);

            // Добавим пару линий для имитации травы
            g.DrawLine(greenPen, 50, 300, 70, 270);
            g.DrawLine(greenPen, 80, 300, 90, 260);
            g.DrawLine(greenPen, 280, 300, 270, 265);
        }
    }
}
