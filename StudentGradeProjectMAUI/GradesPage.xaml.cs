using StudentGradeProjectMAUI.Data.Models;
using StudentGradeProjectMAUI.ViewModels;

namespace StudentGradeProjectMAUI;

[QueryProperty(nameof(Student), "Student")]
public partial class GradesPage : ContentPage
{
    private GradesPageViewModel _viewModel;

    Student student;
    public Student Student
    {
        get => student;
        set
        {
            student = value;
            _viewModel.Student = value;
            OnPropertyChanged();
        }
    }

    public GradesPage(GradesPageViewModel viewModel)
	{
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}