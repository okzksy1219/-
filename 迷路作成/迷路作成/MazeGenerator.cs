
namespace 迷路作成
{
    public partial class MazeGenerator : Form
    {
        private Image? droppedImage = null;
        private Bitmap? mazeImage = null;
        private int[,]? lastMazeData = null;
        private (int x, int y) startPos, goalPos;
        private List<(int x, int y)>? answerPath = null;
        private Color backgroundColor = Color.White;
        private int threshold = 10000;

        public MazeGenerator()
        {
            InitializeComponent();
            Drop_Image.AllowDrop = true;
            Drop_Image.DragEnter += Drop_image_DragEnter;
            Drop_Image.DragDrop += Drop_image_DragDrop;
            Drop_Image.Paint += Drop_image_Paint;
            Low.Click += Low_Click;
            high.Click += high_Click;
            maze.Paint += Maze_Paint;
            answer.Click += answer_Click;
        }

        private void Drop_image_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0 && IsImageFile(files[0])) e.Effect = DragDropEffects.Copy;
                else e.Effect = DragDropEffects.None;
            }
            else e.Effect = DragDropEffects.None;
        }

        private void Drop_image_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0 && IsImageFile(files[0]))
            {
                droppedImage?.Dispose();
                droppedImage = Image.FromFile(files[0]);
                Drop_Image.Invalidate();
            }
        }

        private bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif";
        }

        private void Drop_image_Paint(object sender, PaintEventArgs e)
        {
            if (droppedImage != null)
            {
                e.Graphics.DrawImage(droppedImage, Drop_Image.ClientRectangle);
            }
        }

        private void Low_Click(object sender, EventArgs e)
        {
            if (droppedImage == null) return;
            answerPath = null;
            using (var src = new Bitmap(droppedImage))
            using (var mask = CreateMaskFromBackgroundColor(src, backgroundColor, threshold))
            {
                mazeImage?.Dispose();
                mazeImage = GenerateMazeOnAllWhiteIslands(mask);
            }
            maze.Invalidate();
        }

        private void high_Click(object sender, EventArgs e)
        {
            if (droppedImage == null) return;
            answerPath = null;
            int scale = 2;
            using (var src = new Bitmap(droppedImage))
            using (var highRes = new Bitmap(src.Width * scale, src.Height * scale))
            {
                using (Graphics g = Graphics.FromImage(highRes))
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.DrawImage(src, 0, 0, highRes.Width, highRes.Height);
                }
                using (var mask = CreateMaskFromBackgroundColor(highRes, backgroundColor, threshold))
                {
                    mazeImage?.Dispose();
                    mazeImage = GenerateMazeOnAllWhiteIslands(mask);
                }
            }
            maze.Invalidate();
        }

        private Bitmap CreateMaskFromBackgroundColor(Bitmap src, Color bg, int threshold)
        {
            Bitmap mask = new Bitmap(src.Width, src.Height);
            for (int y = 0; y < src.Height; y++)
            {
                for (int x = 0; x < src.Width; x++)
                {
                    Color c = src.GetPixel(x, y);
                    mask.SetPixel(x, y, ColorDiff(c, bg) >= threshold ? Color.White : Color.Black);
                }
            }
            return mask;
        }

        private int ColorDiff(Color a, Color b)
        {
            int dr = a.R - b.R;
            int dg = a.G - b.G;
            int db = a.B - b.B;
            return dr * dr + dg * dg + db * db;
        }

        private Bitmap GenerateMazeOnAllWhiteIslands(Bitmap binarized)
        {
            int w = binarized.Width;
            int h = binarized.Height;
            var mazeBmp = new Bitmap(w, h);
            int[,] maze = new int[w, h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    maze[x, y] = (binarized.GetPixel(x, y).R > 128) ? 0 : -1;
            var allIslands = new List<List<(int x, int y)>>();
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1; x < w - 1; x++)
                {
                    if (maze[x, y] == 0)
                    {
                        allIslands.Add(CollectIslandWhite(maze, x, y, w, h));
                    }
                }
            }
            foreach (var island in allIslands)
            {
                if (island.Count > 1) ApplyDiggingToIsland(maze, island, w, h);
            }
            ConnectIslands(maze, allIslands, w, h);
            SetStartAndGoal(maze, w, h);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (x == startPos.x && y == startPos.y) mazeBmp.SetPixel(x, y, Color.Red);
                    else if (x == goalPos.x && y == goalPos.y) mazeBmp.SetPixel(x, y, Color.Blue);
                    else mazeBmp.SetPixel(x, y, maze[x, y] == 1 ? Color.White : Color.Black);
                }
            }
            lastMazeData = maze;
            return mazeBmp;
        }

        private List<(int x, int y)> CollectIslandWhite(int[,] maze, int sx, int sy, int w, int h)
        {
            var island = new List<(int x, int y)>();
            var q = new Queue<(int x, int y)>();
            q.Enqueue((sx, sy));
            maze[sx, sy] = 2; // 探索済みの印
            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };
            while (q.Count > 0)
            {
                var (x, y) = q.Dequeue();
                island.Add((x, y));
                for (int d = 0; d < 4; d++)
                {
                    int nx = x + dx[d], ny = y + dy[d];
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h && maze[nx, ny] == 0)
                    {
                        maze[nx, ny] = 2;
                        q.Enqueue((nx, ny));
                    }
                }
            }
            return island;
        }

        private void ApplyDiggingToIsland(int[,] maze, List<(int x, int y)> island, int w, int h)
        {
            var rand = new Random(Guid.NewGuid().GetHashCode());
            foreach (var p in island) maze[p.x, p.y] = 2; // 島を「未生成の道」に設定
            var (sx, sy) = island[rand.Next(island.Count)];
            var stack = new Stack<(int x, int y)>();
            maze[sx, sy] = 1; // 1ピクセルを道にする
            stack.Push((sx, sy));
            int[] dx = { 0, 0, -2, 2 };
            int[] dy = { -2, 2, 0, 0 };
            while (stack.Count > 0)
            {
                var (x, y) = stack.Peek();
                var dirs = new List<int>();
                for (int i = 0; i < 4; i++)
                {
                    int nx = x + dx[i], ny = y + dy[i];
                    int mx = x + dx[i] / 2, my = y + dy[i] / 2;
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h && maze[nx, ny] == 2 && maze[mx, my] == 2)
                    {
                        dirs.Add(i);
                    }
                }
                if (dirs.Count > 0)
                {
                    int dir = dirs[rand.Next(dirs.Count)];
                    int nx = x + dx[dir], ny = y + dy[dir];
                    int mx = x + dx[dir] / 2, my = y + dy[dir] / 2;
                    maze[nx, ny] = 1;
                    maze[mx, my] = 1;
                    stack.Push((nx, ny));
                }
                else stack.Pop();
            }
            foreach (var p in island)
            {
                if (maze[p.x, p.y] == 2) maze[p.x, p.y] = -1; // 掘られなかった部分を壁に戻す
            }
        }

        private void ConnectIslands(int[,] maze, List<List<(int x, int y)>> allIslands, int w, int h)
        {
            if (allIslands.Count <= 1) return;
            // 各島から、実際の「道（1）」になっているピクセルだけを抽出する
            var islandPaths = new List<List<(int x, int y)>>();
            foreach (var island in allIslands)
            {
                var paths = new List<(int x, int y)>();
                foreach (var point in island)
                {
                    if (maze[point.x, point.y] == 1)
                    {
                        paths.Add(point);
                    }
                }
                if (paths.Count > 0)
                {
                    islandPaths.Add(paths);
                }
            }
            if (islandPaths.Count <= 1) return;
            // 実際の「道」リストを使って島同士を接続する
            for (int i = 1; i < islandPaths.Count; i++)
            {
                var currentPath = islandPaths[i];
                var connectedPaths = new List<(int x, int y)>();
                for (int j = 0; j < i; j++)
                {
                    connectedPaths.AddRange(islandPaths[j]);
                }
                double minDistanceSq = double.MaxValue;
                (int x, int y) bestPointCurrent = (-1, -1);
                (int x, int y) bestPointConnected = (-1, -1);
                // 処理が重くなりすぎないように、探索する点の数を間引く
                int stepCurrent = Math.Max(1, currentPath.Count / 20 + 1);
                int stepConnected = Math.Max(1, connectedPaths.Count / 100 + 1);
                for (int k = 0; k < currentPath.Count; k += stepCurrent)
                {
                    var p1 = currentPath[k];
                    for (int l = 0; l < connectedPaths.Count; l += stepConnected)
                    {
                        var p2 = connectedPaths[l];
                        int dx_ = p1.x - p2.x;
                        int dy_ = p1.y - p2.y;
                        double distSq = dx_ * dx_ + dy_ * dy_;
                        if (distSq < minDistanceSq)
                        {
                            minDistanceSq = distSq;
                            bestPointCurrent = p1;
                            bestPointConnected = p2;
                        }
                    }
                }
                if (bestPointCurrent.x != -1)
                {
                    CarvePath(maze, bestPointCurrent, bestPointConnected, w, h);
                }
            }
        }

        private void CarvePath(int[,] maze, (int x, int y) start, (int x, int y) end, int w, int h)
        {
            int currentX = start.x;
            int currentY = start.y;
            // まず横に移動
            while (currentX != end.x)
            {
                if (currentX >= 0 && currentX < w && currentY >= 0 && currentY < h)
                {
                    maze[currentX, currentY] = 1;
                }
                currentX += (end.x > start.x) ? 1 : -1;
            }
            // 次に縦に移動
            while (currentY != end.y)
            {
                if (currentX >= 0 && currentX < w && currentY >= 0 && currentY < h)
                {
                    maze[currentX, currentY] = 1;
                }
                currentY += (end.y > start.y) ? 1 : -1;
            }
            // 最後に終点を確実に道にする
            if (end.x >= 0 && end.x < w && end.y >= 0 && end.y < h)
            {
                maze[end.x, end.y] = 1;
            }
        }

        private void SetStartAndGoal(int[,] maze, int w, int h)
        {
            startPos = (-1, -1);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (maze[x, y] == 1) { startPos = (x, y); goto FoundStart; }
                }
            }
        FoundStart:
            goalPos = (-1, -1);
            for (int y = h - 1; y >= 0; y--)
            {
                for (int x = w - 1; x >= 0; x--)
                {
                    if (maze[x, y] == 1) { goalPos = (x, y); return; }
                }
            }
        }

        private void Maze_Paint(object sender, PaintEventArgs e)
        {
            if (mazeImage != null)
            {
                e.Graphics.DrawImage(mazeImage, maze.ClientRectangle);
                // answerPathに有効な経路があれば、それを描画
                if (answerPath != null && answerPath.Count > 1)
                {
                    float scaleX = (float)maze.ClientSize.Width / mazeImage.Width;
                    float scaleY = (float)maze.ClientSize.Height / mazeImage.Height;
                    // ペンの太さもスケーリングに合わせて調整
                    using (var p = new Pen(Color.Red, Math.Max(1, scaleX * 1.5f)))
                    {
                        var points = new PointF[answerPath.Count];
                        for (int i = 0; i < answerPath.Count; i++)
                        {
                            // 各点の中心を通るように座標を調整
                            points[i] = new PointF(answerPath[i].x * scaleX + scaleX / 2, answerPath[i].y * scaleY + scaleY / 2);
                        }
                        e.Graphics.DrawLines(p, points);
                    }
                }
            }
        }

        private void answer_Click(object sender, EventArgs e)
        {
            if (lastMazeData == null || mazeImage == null) return;
            // 経路探索を実行
            var path = FindShortestPath(lastMazeData, startPos, goalPos);
            if (path == null)
            {
                MessageBox.Show("経路が見つかりませんでした。");
                return;
            }
            // 見つかった経路をクラス変数に保存
            answerPath = path;
            // mazeコントロールを再描画（これによりMaze_Paintが呼ばれる）
            maze.Invalidate();
        }

        private List<(int x, int y)>? FindShortestPath(int[,] maze, (int x, int y) start, (int x, int y) goal)
        {
            int w = maze.GetLength(0);
            int h = maze.GetLength(1);
            var visited = new bool[w, h];
            var prev = new (int, int)[w, h];
            var q = new Queue<(int x, int y)>();
            // スタート地点やゴール地点が無効な場合（迷路がない等）はnullを返す
            if (start.x < 0 || goal.x < 0 || maze[start.x, start.y] != 1) return null;
            q.Enqueue(start);
            visited[start.x, start.y] = true;
            prev[start.x, start.y] = (-1, -1);
            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };
            while (q.Count > 0)
            {
                var (x, y) = q.Dequeue();
                if ((x, y) == goal)
                {
                    var path = new List<(int x, int y)>();
                    for (var p = goal; p.x != -1; p = prev[p.x, p.y])
                        path.Add(p);
                    path.Reverse();
                    return path;
                }
                for (int d = 0; d < 4; d++)
                {
                    int nx = x + dx[d], ny = y + dy[d];
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h &&
                        maze[nx, ny] == 1 && !visited[nx, ny])
                    {
                        visited[nx, ny] = true;
                        prev[nx, ny] = (x, y);
                        q.Enqueue((nx, ny));
                    }
                }
            }
            return null; // 経路が見つからなかった場合
        }

    }
}