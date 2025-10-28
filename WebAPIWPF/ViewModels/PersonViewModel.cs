using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;
using WebAPIWPF.Commands;
using Models.Models;
using System.Windows;
using System.ComponentModel;

namespace WebAPIWPF.ViewModels
{
    public class PersonViewModel : ViewModelBase
    {
        private ObservableCollection<Person> _characters;
        private Person _newCharacter;
        private Person _editCharacter;
        private readonly HttpClient _httpClient;
        private int _searchId;

        public PersonViewModel()
        {
            _httpClient = new HttpClient();
            _characters = new ObservableCollection<Person>();
            _newCharacter = new Person
            {
                name = "Nueva Persona",
                age = 18
            };
            _editCharacter = new Person
            {
                name = string.Empty,
                age = 0
            };
        }

        public ObservableCollection<Person> Characters
        {
            get => _characters;
            set
            {
                _characters = value;
                OnPropertyChanged(nameof(Characters));
            }
        }

        public Person NewCharacter
        {
            get => _newCharacter;
            set
            {
                _newCharacter = value;
                OnPropertyChanged(nameof(NewCharacter));
            }
        }

        public Person EditCharacter
        {
            get => _editCharacter;
            set
            {
                _editCharacter = value;
                OnPropertyChanged(nameof(EditCharacter));
            }
        }

        public int SearchId
        {
            get => _searchId;
            set
            {
                _searchId = value;
                OnPropertyChanged(nameof(SearchId));
            }
        }

        public ICommand LoadCharacterCommand => new RelayCommand(_ => LoadCharacters());
        public ICommand SearchCharacterByIdCommand => new RelayCommand(SearchCharacterById);
        public ICommand AddCommand => new RelayCommand(AddCharacter);
        public ICommand EditCommand => new RelayCommand(EditCharacterMethod);
        public ICommand DeleteCommand => new RelayCommand(DeleteCharacter);

        private async void LoadCharacters()
        {
            try
            {
                var response = await _httpClient.GetStringAsync("https://localhost:44373/api/Person");
                var characters = JsonSerializer.Deserialize<List<Person>>(response);

                if (characters != null)
                {
                    foreach (var character in characters)
                    {
                        character.recordtime = DateTimeOffset.FromUnixTimeMilliseconds(character.recordtimetomilliseconds).DateTime.ToLocalTime();
                    }

                    Characters = new ObservableCollection<Person>(characters);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando personas: {ex.Message}");
            }
        }

        private async void SearchCharacterById(object parameter)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"https://localhost:44373/api/Person/{SearchId}");
                var character = JsonSerializer.Deserialize<Person>(response);

                if (character != null)
                {
                    character.recordtime = DateTimeOffset.FromUnixTimeMilliseconds(character.recordtimetomilliseconds).DateTime.ToLocalTime();

                    Characters = new ObservableCollection<Person> { character };
                    EditCharacter = new Person
                    {
                        id = character.id,
                        name = character.name,
                        age = character.age,
                        recordtime = character.recordtime
                    };
                }
                else
                {
                    MessageBox.Show($"Persona con ID {SearchId} no encontrada.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error buscando persona: {ex.Message}");
            }
        }

        private async void AddCharacter(object parameter)
        {
            try
            {
                NewCharacter.recordtime = DateTime.UtcNow;

                var json = JsonSerializer.Serialize(NewCharacter);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("https://localhost:44373/api/Person", content);

                if (response.IsSuccessStatusCode)
                {
                    Characters.Add(NewCharacter);
                    NewCharacter = new Person
                    {
                        name = "Nueva Persona",
                        age = 18
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error añadiendo persona: {ex.Message}");
            }
        }

        private async void EditCharacterMethod(object parameter)
        {
            if (EditCharacter != null && EditCharacter.id == SearchId)
            {
                try
                {
                    var json = JsonSerializer.Serialize(EditCharacter);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await _httpClient.PutAsync($"https://localhost:44373/api/Person/{SearchId}", content);

                    if (response.IsSuccessStatusCode)
                    {
                        LoadCharacters();
                        MessageBox.Show("La persona ha sido editada exitosamente.");
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Error al editar la persona. Respuesta del servidor: {errorContent}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error editando persona: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show($"Persona con ID {SearchId} no encontrada.");
            }
        }

        private async void DeleteCharacter(object parameter)
        {
            var characterToDelete = Characters.FirstOrDefault(c => c.id == SearchId);

            if (characterToDelete != null)
            {
                try
                {
                    var response = await _httpClient.DeleteAsync($"https://localhost:44373/api/Person/{SearchId}");

                    if (response.IsSuccessStatusCode)
                    {
                        Characters.Remove(characterToDelete);
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar la persona.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error eliminando persona: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show($"Persona con ID {SearchId} no encontrada.");
            }
        }
    }
}