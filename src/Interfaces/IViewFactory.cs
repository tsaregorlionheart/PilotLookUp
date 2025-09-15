using PilotLookUp.Objects;
using Ascon.Pilot.Bim.SDK.ModelStorage;

namespace PilotLookUp.Interfaces
{
    public interface IViewFactory
    {
        void LookSelection(ObjectSet selected);
        void LookDB();
        void SearchPage();
        void LookModel(IModelStorage modelStorage);
    }
}
