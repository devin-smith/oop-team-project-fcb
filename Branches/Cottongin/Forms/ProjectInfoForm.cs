namespace FountainCityBakery.Branches.Cottongin.Forms;

/// <summary>
/// Project information form: project name, student name, phase, class, today's date and a short description.
/// Layout and colors are in ProjectInfoForm.Designer.cs, so edit them with the Visual Studio Designer.
/// </summary>
public partial class ProjectInfoForm : Form
{
    // ---- ADD YOUR CLASS NUMBER BEFORE SUBMITTING ----
    private const string StudentName = "Cooper Osborne";
    private const string ClassNameAndNumber = "Object Oriented Programming - [Class Number]";
    // -------------------------------------------------

    private const string ProjectName = "OliveBranchBakes";
    private const string CurrentPhase = "Phase 3C";
    private const string ProjectDescription =
        "A Windows desktop application for Olive Branch Bakes, a home bakery that grew out of a " +
        "church service ministry. It replaces sticky notes and Facebook messages with one place " +
        "to record orders for guest and account customers, track order status, and keep pickup " +
        "times, pricing and accounts consistent.";

    public ProjectInfoForm()
    {
        InitializeComponent();

        lblProjectNameValue.Text = ProjectName;
        lblStudentNameValue.Text = StudentName;
        lblPhaseValue.Text = CurrentPhase;
        lblClassNameValue.Text = ClassNameAndNumber;
        lblDateValue.Text = DateTime.Today.ToString("dddd, MMMM d, yyyy");
        lblDescriptionValue.Text = ProjectDescription;
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
