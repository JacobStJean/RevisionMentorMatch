using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System.Collections.ObjectModel;

namespace MentorMatch.ViewModels.Pages
{
    public class AffichageMentorsViewModel : BaseViewModel
    {
        private readonly IMentorDataProvider _mentorDataProvider;

        public ObservableCollection<MentorViewModel> Mentors { get; }
            = new ObservableCollection<MentorViewModel>();

        public AffichageMentorsViewModel(IMentorDataProvider mentorDataProvider)
        {
            _mentorDataProvider = mentorDataProvider;
        }

        public void ChargerDonnees()
        {
            Mentors.Clear();

            foreach (EtudiantMentor mentor in _mentorDataProvider.GetTousMentorsAvecDemandes())
            {
                Mentors.Add(new MentorViewModel(mentor));
            }
        }
    }
}