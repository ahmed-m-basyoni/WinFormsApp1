namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        StudentQueue queue = new StudentQueue();
        StudentStack undoStack = new StudentStack();
        Dictionary<int, Student> index = new Dictionary<int, Student>();


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void RefreshList()
        {
            lstQueue.Items.Clear();
            foreach (Student s in queue.ToList())
            {
                lstQueue.Items.Add(s.Id + " - " + s.Name + " - " + s.Service + " - P" + s.Priority);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Enter a number in ID");
                return;
            }
            int priority;
            if (!int.TryParse(cmbPriority.Text, out priority))
            {
                MessageBox.Show("Choose a priority");
                return;
            }
            if (txtName.Text == "" || cmbService.Text == "")
            {
                MessageBox.Show("Enter name and choose a service");
                return;
            }
            Student s = new Student();
            s.Id = id;
            s.Name = txtName.Text;
            s.Service = cmbService.Text;
            s.Priority = priority;
            queue.Enqueue(s);
            index[id] = s;
            RefreshList();
            txtId.Clear();
            txtName.Clear();
        }

        private void btnServe_Click(object sender, EventArgs e)
        {
            Student s = queue.Dequeue();
            if (s == null)
            {
                MessageBox.Show("Queue is empty");
                return;
            }
            undoStack.Push(s);
            index.Remove(s.Id);
            RefreshList();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            Student s = undoStack.Pop();
            if (s == null)
            {
                MessageBox.Show("Nothing to undo");
                return;
            }
            queue.Enqueue(s);
            index[s.Id] = s;
            RefreshList();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Enter a number in ID");
                return;
            }
            if (index.ContainsKey(id))
            {
                Student s = index[id];
                MessageBox.Show(s.Id + " - " + s.Name + " - " + s.Service);
            }
            else
            {
                MessageBox.Show("Student not found in the queue");
            }
        }
    }
}