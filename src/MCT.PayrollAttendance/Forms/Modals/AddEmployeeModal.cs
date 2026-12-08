using System.ComponentModel;
using System.Drawing.Drawing2D;
using MCT.PayrollAttendance.Configuration;
using MCT.PayrollAttendance.Controls;
using MCT.PayrollAttendance.Models;

namespace MCT.PayrollAttendance.Forms.Modals;

/// <summary>
/// Modal dialog for adding a new employee record to the directory.
/// </summary>
public class AddEmployeeModal : BaseModalForm
{
    private readonly AppTextBox _txtFullName;
    private readonly AppTextBox _txtPosition;
    private readonly AppTextBox _txtEmail;
    private readonly AppTextBox _txtPhone;
    private readonly AppTextBox _txtSalary;
    private readonly RoundedDropdown _cmbCompany;
    private readonly RoundedDropdown _cmbDepartment;
    private readonly RoundedDropdown _cmbEmploymentType;
    private readonly RoundedDropdown _cmbStatus;
    private readonly DateTimePicker _dtpDateHired;
    private readonly string _nextEmployeeId;
    private readonly EmployeeRecord? _existingEmployee;

    public EmployeeRecord? CreatedEmployee { get; private set; }

    public AddEmployeeModal(string nextEmployeeId, EmployeeRecord? existingEmployee = null)
    {
        _nextEmployeeId = existingEmployee?.EmployeeId ?? nextEmployeeId;
        _existingEmployee = existingEmployee;
        Size = new Size(640, 700);
        MinimumSize = new Size(540, 540);
        BackColor = AppTheme.Colors.SurfaceModal;

        var header = BuildUnifiedHeader(existingEmployee is null ? "Add Employee" : "Edit Employee", asBadge: false);

        var btnCancel = new AppButton
        {
            Variant = AppButtonVariant.SecondaryOutline,
            Text = "Cancel",
            Size = new Size(110, 42)
        };
        btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        var btnSave = new AppButton
        {
            Variant = AppButtonVariant.PrimaryStandard,
            Text = "Save Employee",
            Size = new Size(150, 42),
            Margin = new Padding(12, 0, 0, 0)
        };
        btnSave.Click += (_, _) => HandleSave();

        var footer = BuildUnifiedFooter(btnCancel, btnSave);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppTheme.Colors.SurfaceModal,
            Padding = new Padding(24, 16, 24, 16)
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            BackColor = AppTheme.Colors.SurfaceModal
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        _txtFullName = CreateField("Full Name", "e.g. Juan Dela Cruz");
        _txtPosition = CreateField("Position", "e.g. Operations Supervisor");
        _txtEmail = CreateField("Email Address", "juan.delacruz@mct.com");
        _txtPhone = CreateField("Contact Number", "209 555-0188");
        _txtSalary = CreateField("Basic Salary (PHP)", "25000");

        _cmbCompany = CreateDropdown(["MCT Hotel", "MCT Corp", "MCT Tech", "MCT Logistics"]);
        _cmbDepartment = CreateDropdown(["Operations", "HR", "IT", "Finance"]);
        _cmbEmploymentType = CreateDropdown(["Regular", "Probationary", "Contractual"]);
        _cmbStatus = CreateDropdown(["Active", "Inactive"]);

        _dtpDateHired = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Font = AppTheme.Typography.Body(),
            Dock = DockStyle.Fill,
            Value = DateTime.Today
        };
        var dateWrap = new RoundedPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            CornerRadius = AppTheme.Radii.InputLarge,
            BackColor = AppTheme.Colors.SurfaceModal,
            BorderColor = AppTheme.Colors.BorderModal,
            BorderThickness = 1f,
            Padding = new Padding(10, 7, 10, 5)
        };
        dateWrap.Controls.Add(_dtpDateHired);

        grid.Controls.Add(_txtFullName, 0, 0);
        grid.Controls.Add(_txtPosition, 1, 0);
        grid.Controls.Add(_txtEmail, 0, 1);
        grid.Controls.Add(_txtPhone, 1, 1);
        grid.Controls.Add(WrapLabeled("Company", _cmbCompany), 0, 2);
        grid.Controls.Add(WrapLabeled("Department", _cmbDepartment), 1, 2);
        grid.Controls.Add(WrapLabeled("Employment Type", _cmbEmploymentType), 0, 3);
        grid.Controls.Add(WrapLabeled("Status", _cmbStatus), 1, 3);
        grid.Controls.Add(_txtSalary, 0, 4);
        grid.Controls.Add(WrapLabeled("Date Hired", dateWrap), 1, 4);

        body.Controls.Add(grid);

        Controls.Add(body);
        Controls.Add(footer);
        Controls.Add(header);

        if (existingEmployee is not null)
        {
            _txtFullName.Text = existingEmployee.FullName;
            _txtPosition.Text = existingEmployee.Position;
            _txtEmail.Text = existingEmployee.Email;
            _txtPhone.Text = existingEmployee.Phone;
            _txtSalary.Text = existingEmployee.BasicSalary.ToString("0");
            _cmbCompany.SelectedItem = existingEmployee.Company;
            _cmbDepartment.SelectedItem = existingEmployee.Department;
            _cmbEmploymentType.SelectedItem = existingEmployee.EmploymentType;
            _cmbStatus.SelectedItem = existingEmployee.Status;
            _dtpDateHired.Value = existingEmployee.DateHired;
        }
    }

    private static AppTextBox CreateField(string label, string placeholder) => new()
    {
        LabelText = label,
        PlaceholderText = placeholder,
        BoxFillColor = AppTheme.Colors.SurfaceModal,
        DefaultBorderColor = AppTheme.Colors.BorderModal,
        CornerRadius = AppTheme.Radii.InputLarge,
        Dock = DockStyle.Fill,
        Height = 76,
        Margin = new Padding(6, 4, 6, 4)
    };

    private static RoundedDropdown CreateDropdown(string[] items) => new(items);

    private static Control WrapLabeled(string label, Control input)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Height = 76,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(6, 4, 6, 4),
            BackColor = Color.Transparent
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        panel.Controls.Add(new Label
        {
            Text = label,
            Font = AppTheme.Typography.Label(),
            ForeColor = AppTheme.Colors.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        panel.Controls.Add(input, 0, 1);
        return panel;
    }

    private void HandleSave()
    {
        bool valid = true;
        if (string.IsNullOrWhiteSpace(_txtFullName.Text))
        {
            _txtFullName.ErrorMessage = "Full Name is required.";
            valid = false;
        }
        else
        {
            _txtFullName.ErrorMessage = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(_txtPosition.Text))
        {
            _txtPosition.ErrorMessage = "Position is required.";
            valid = false;
        }
        else
        {
            _txtPosition.ErrorMessage = string.Empty;
        }

        if (string.IsNullOrWhiteSpace(_txtEmail.Text) || !_txtEmail.Text.Contains('@'))
        {
            _txtEmail.ErrorMessage = "Valid email is required.";
            valid = false;
        }
        else
        {
            _txtEmail.ErrorMessage = string.Empty;
        }

        if (!decimal.TryParse(_txtSalary.Text.Trim(), out decimal salary) || salary <= 0)
        {
            _txtSalary.ErrorMessage = "Enter a valid positive salary.";
            valid = false;
        }
        else
        {
            _txtSalary.ErrorMessage = string.Empty;
        }

        if (!valid)
        {
            return;
        }

        string name = _txtFullName.Text.Trim();
        CreatedEmployee = new EmployeeRecord(
            EmployeeId: _nextEmployeeId,
            Initials: EmployeeDirectoryService.ComputeInitials(name),
            FullName: name,
            Company: _cmbCompany.SelectedItem,
            Department: _cmbDepartment.SelectedItem,
            Position: _txtPosition.Text.Trim(),
            EmploymentType: _cmbEmploymentType.SelectedItem,
            Status: _cmbStatus.SelectedItem,
            DateHired: _dtpDateHired.Value.Date,
            Email: _txtEmail.Text.Trim(),
            Phone: string.IsNullOrWhiteSpace(_txtPhone.Text) ? "209 555-0100" : _txtPhone.Text.Trim(),
            BasicSalary: salary,
            Allowances: _existingEmployee?.Allowances ?? 3000m,
            WorkingDays: _existingEmployee?.WorkingDays ?? [false, true, true, true, true, true, false]);

        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed class RoundedDropdown : RoundedPanel
    {
        private readonly ContextMenuStrip _menu;
        private string _selectedItem;

        public RoundedDropdown(string[] items)
        {
            Dock = DockStyle.Top;
            Height = 40;
            CornerRadius = AppTheme.Radii.InputLarge;
            BackColor = AppTheme.Colors.SurfaceModal;
            BorderColor = AppTheme.Colors.BorderModal;
            BorderThickness = 1f;
            Cursor = Cursors.Hand;

            _selectedItem = items.Length > 0 ? items[0] : string.Empty;
            _menu = new ContextMenuStrip
            {
                Renderer = new MctMenuRenderer(),
                ShowImageMargin = false,
                BackColor = AppTheme.Colors.SurfaceWhite,
                Font = AppTheme.Typography.Body()
            };

            foreach (string item in items)
            {
                var menuItem = new ToolStripMenuItem(item);
                menuItem.Click += (_, _) => SelectedItem = item;
                _menu.Items.Add(menuItem);
            }

            _menu.Opened += (_, _) =>
            {
                BorderColor = AppTheme.Colors.PrimaryFocus;
                BorderThickness = 2f;
            };
            _menu.Closed += (_, _) =>
            {
                BorderColor = AppTheme.Colors.BorderModal;
                BorderThickness = 1f;
            };

            Click += (_, _) => _menu.Show(this, new Point(0, Height + 4));
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value ?? string.Empty;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var textRect = new Rectangle(12, 0, Math.Max(20, Width - 40), Height);
            TextRenderer.DrawText(
                e.Graphics,
                _selectedItem,
                AppTheme.Typography.Body(),
                textRect,
                AppTheme.Colors.TextDark,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            using var pen = new Pen(AppTheme.Colors.TextSecondary, 1.5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            int cx = Width - 20;
            int cy = Height / 2 - 2;
            e.Graphics.DrawLines(pen, [new Point(cx - 4, cy), new Point(cx, cy + 4), new Point(cx + 4, cy)]);
        }
    }
}
