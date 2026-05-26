using System;
using System.Drawing;
using System.Windows.Forms;

public class ActionForm : Form
{
    public string SelectedAction { get; private set; }

    public ActionForm(string title, string[] actions)
    {
        this.Text = title;
        this.Size = new Size(300, 200);
        this.StartPosition = FormStartPosition.CenterParent;

        int y = 20;

        foreach (var action in actions)
        {
            Button btn = new Button
            {
                Text = action,
                Location = new Point(50, y),
                Size = new Size(180, 30)
            };

            btn.Click += (s, e) =>
            {
                SelectedAction = action;
                this.DialogResult = DialogResult.OK;
            };

            this.Controls.Add(btn);
            y += 40;
        }
    }
}