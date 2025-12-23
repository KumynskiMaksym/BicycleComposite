using BicycleComposite.Model;

namespace BicycleComposite
{
    public partial class Form1 : Form
    {
        private readonly Bicycle bicycle = new("Велосипед");
        private readonly Dictionary<TreeNode, IBikeComponent> nodeMap = new();
        public Form1()
        {
            InitializeComponent();

            treeComponents.AfterSelect += (_, __) =>
            {
                UpdatePreview();
                UpdateTotals();
            };

            btnLoadDemo.Click += (_, __) => LoadDemo();
            btnAddAssembly.Click += (_, __) => AddAssembly();
            btnAddPart.Click += (_, __) => AddPart();
            btnRemove.Click += (_, __) => RemoveSelected();

            RefreshTree();
            UpdateTotals();
        }
        private void LoadDemo()
        {
            bicycle.Root.Children.ToList().ForEach(_ => { });
            var root = bicycle.Root;
            var temp = new BikeAssembly(root.GetName());

            // Збірки
            var frame = new BikeAssembly("Рама");
            frame.Add(new BikePart("Сідло", 900m, 0.45));
            frame.Add(new BikePart("Кермо", 750m, 0.55));

            var wheelFront = new BikeAssembly("Переднє колесо");
            wheelFront.Add(new BikePart("Обід", 600m, 0.60));
            wheelFront.Add(new BikePart("Покришка", 450m, 0.75));
            wheelFront.Add(new BikePart("Камера", 180m, 0.20));

            var wheelRear = new BikeAssembly("Заднє колесо");
            wheelRear.Add(new BikePart("Обід", 600m, 0.60));
            wheelRear.Add(new BikePart("Покришка", 450m, 0.75));
            wheelRear.Add(new BikePart("Камера", 180m, 0.20));
            wheelRear.Add(new BikePart("Касета", 1200m, 0.35));

            var drivetrain = new BikeAssembly("Трансмісія");
            drivetrain.Add(new BikePart("Ланцюг", 500m, 0.30));
            drivetrain.Add(new BikePart("Система шатунів", 1500m, 0.85));
            drivetrain.Add(new BikePart("Перемикач", 1100m, 0.33));

            temp.Add(frame);
            temp.Add(wheelFront);
            temp.Add(wheelRear);
            temp.Add(drivetrain);
            temp.Add(new BikePart("Гальма (набір)", 1400m, 0.55));

            bicycle.Root.Clear();
            foreach (var c in temp.Children) bicycle.Root.Add(c);

            RefreshTree();
            UpdateTotals();
            UpdatePreview();
        }

        private void RefreshTree()
        {
            treeComponents.BeginUpdate();
            treeComponents.Nodes.Clear();
            nodeMap.Clear();

            var rootNode = CreateNode(bicycle.Root);
            treeComponents.Nodes.Add(rootNode);
            rootNode.Expand();

            treeComponents.EndUpdate();
        }

        private TreeNode CreateNode(IBikeComponent component)
        {
            var node = new TreeNode(component.GetName());
            nodeMap[node] = component;

            if (component is BikeAssembly assembly)
            {
                foreach (var child in assembly.Children)
                    node.Nodes.Add(CreateNode(child));
            }

            return node;
        }

        private void AddAssembly()
        {
            var parent = GetSelectedAssemblyOrRoot();
            if (parent is null) return;

            var name = Prompt("Назва збірки:", "Нова збірка");
            if (string.IsNullOrWhiteSpace(name)) return;

            parent.Add(new BikeAssembly(name.Trim()));
            RefreshTree();
        }

        private void AddPart()
        {
            var parent = GetSelectedAssemblyOrRoot();
            if (parent is null) return;

            var name = Prompt("Назва деталі:", "Нова деталь");
            if (string.IsNullOrWhiteSpace(name)) return;

            var priceText = Prompt("Ціна (грн):", "0");
            if (!decimal.TryParse(priceText, out var price) || price < 0) { MessageBox.Show("Некоректна ціна."); return; }

            var weightText = Prompt("Вага (кг):", "0");
            if (!double.TryParse(weightText, out var weight) || weight < 0) { MessageBox.Show("Некоректна вага."); return; }

            parent.Add(new BikePart(name.Trim(), price, weight));
            RefreshTree();
        }

        private void RemoveSelected()
        {
            var selected = treeComponents.SelectedNode;
            if (selected is null) return;

            if (selected.Parent is null)
            {
                MessageBox.Show("Корінь видаляти не можна.");
                return;
            }

            var parentNode = selected.Parent;
            if (!nodeMap.TryGetValue(parentNode, out var parentComponent)) return;
            if (parentComponent is not BikeAssembly parentAssembly) return;

            if (!nodeMap.TryGetValue(selected, out var selectedComponent)) return;

            parentAssembly.Remove(selectedComponent);
            RefreshTree();
            UpdateTotals();
            UpdatePreview();
        }

        private BikeAssembly? GetSelectedAssemblyOrRoot()
        {
            var selected = treeComponents.SelectedNode;
            if (selected is null)
                return bicycle.Root;

            if (!nodeMap.TryGetValue(selected, out var comp))
                return bicycle.Root;

            return comp as BikeAssembly ?? bicycle.Root;
        }

        private void UpdateTotals()
        {
            IBikeComponent comp = bicycle.Root;

            var selected = treeComponents.SelectedNode;
            if (selected is not null && nodeMap.TryGetValue(selected, out var selectedComp))
                comp = selectedComp;

            lblTotal.Text = $"Сума: {comp.GetPrice():0.00} грн | Вага: {comp.GetWeight():0.###} кг";
        }

        private void UpdatePreview()
        {
            var selected = treeComponents.SelectedNode;
            if (selected is null || !nodeMap.TryGetValue(selected, out var comp))
            {
                txtPreview.Text = bicycle.Root.Display();
                return;
            }

            txtPreview.Text = comp.Display();
        }

        private static string Prompt(string title, string defaultValue)
        {
            using var form = new Form { Width = 420, Height = 160, Text = title, StartPosition = FormStartPosition.CenterParent };
            var tb = new TextBox { Left = 12, Top = 20, Width = 380, Text = defaultValue };
            var ok = new Button { Text = "OK", Left = 232, Width = 75, Top = 60, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 317, Width = 75, Top = 60, DialogResult = DialogResult.Cancel };
            form.Controls.AddRange([tb, ok, cancel]);
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            return form.ShowDialog() == DialogResult.OK ? tb.Text : "";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLoadDemo_Click(object sender, EventArgs e)
        {

        }
    }
}
