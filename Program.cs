using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

class TodoList : Form
{
    private TextBox _taskInput;
    private Button _addButton;
    private ListBox _taskList;

    public TodoList()
    {
        this.Text = "Мои дела";
        this.Size = new Size(300, 300);

        _taskInput = new TextBox
        {
            Location = new Point(20, 20),
            Size = new Size(180, 20)
        };

        _addButton = new Button
        {
            Text = "Добавить",
            Location = new Point(210, 18),
            Size = new Size(60, 25)
        };

        _taskList = new ListBox
        {
            Location = new Point(20, 60),
            Size = new Size(250, 180)
        };

        _addButton.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(_taskInput.Text))
            {
                _taskList.Items.Add(_taskInput.Text);
                _taskInput.Clear();
            }
        };

        this.Controls.Add(_taskInput);
        this.Controls.Add(_addButton);
        this.Controls.Add(_taskList);
    }

    [STAThread]
    static void Main() => Application.Run(new TodoList());
}