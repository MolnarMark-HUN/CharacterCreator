using CharacterCreator.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharacterCreator.ViewModel
{
    public class CharacterViewModel : ViewModelBase
    {
        private CharacterModel _characterModel;
        public CharacterViewModel(CharacterModel model) {
        _characterModel = model;
        
        }
    }
}
