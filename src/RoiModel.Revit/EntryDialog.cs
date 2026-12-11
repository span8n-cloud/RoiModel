using System.Drawing;
using System.Windows.Forms;

namespace RoiModel.Revit;

internal sealed class RevitWindow(IntPtr handle) : IWin32Window
{
    public IntPtr Handle { get; } = handle;
}

internal sealed class EntryDialog : Form
{
    private readonly TableLayoutPanel fields;

    public EntryDialog(string title, string instructions, string action)
    {
        Text = $"RoiModel | {title}";
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Fill,
            ColumnCount = 1, Padding = new Padding(20), BackColor = SystemColors.Window
        };

        layout.Controls.Add(new Label
        {
            Text = title, AutoSize = true, Font = new Font(Font, FontStyle.Bold),
            ForeColor = SystemColors.WindowText, Margin = new Padding(0, 0, 0, 8)
        });
        layout.Controls.Add(new Label
        {
            Text = instructions, AutoSize = true, MaximumSize = new Size(445, 0),
            ForeColor = SystemColors.WindowText, Margin = new Padding(0, 0, 0, 16)
        });

        fields = new TableLayoutPanel
        {
            AutoSize = true, ColumnCount = 2, Dock = DockStyle.Top, Margin = Padding.Empty
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        layout.Controls.Add(fields);

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false, Margin = new Padding(0, 12, 0, 0)
        };
        var confirm = new Button { Text = action, AutoSize = true, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "ยกเลิก", AutoSize = true, DialogResult = DialogResult.Cancel };
        buttons.Controls.Add(confirm);
        buttons.Controls.Add(cancel);
        layout.Controls.Add(buttons);

        Controls.Add(layout);
        AcceptButton = confirm;
        CancelButton = cancel;
    }

    public TextBox AddText(string label, string value, int maxLength) =>
        AddField(label, new TextBox { Text = value, MaxLength = maxLength });

    public NumericUpDown AddNumber(string label, decimal value, decimal min, decimal max, int decimals = 0) =>
        AddField(label, new NumericUpDown
        {
            Minimum = min, Maximum = max, Value = value, DecimalPlaces = decimals, ThousandsSeparator = true
        });

    public ComboBox AddChoice(string label, object[] options)
    {
        var field = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        field.Items.AddRange(options);
        field.SelectedIndex = 0;
        return AddField(label, field);
    }

    private T AddField<T>(string name, T field) where T : Control
    {
        int row = fields.RowCount++;
        fields.Controls.Add(new Label
        {
            Text = name, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 3, 12, 3)
        }, 0, row);
        field.AccessibleName = name;
        field.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fields.Controls.Add(field, 1, row);
        return field;
    }
}
