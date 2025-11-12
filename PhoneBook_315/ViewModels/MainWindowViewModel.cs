using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PhoneBook_315.Models;

namespace PhoneBook_315.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private readonly DataBaseContext _db = new();
    
    public ObservableCollection<Person> Persons { get; } = [];
    private Person? _selectedPerson;
    public Person? SelectedPerson { get => _selectedPerson; set => SetProperty(ref _selectedPerson, value); }
    
    public ICommand LoadCommand { get; }

    public MainWindowViewModel()
    {
        LoadCommand = new LambdaCommand(_ =>
        {
            var persons = _db.Persons
                .Include(p => p.Phones)
                .ToList();
            
            Persons.Clear();
            foreach (var person in persons)
            {
                Persons.Add(person);
            }
        });
    }
}