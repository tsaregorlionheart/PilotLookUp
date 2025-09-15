using PilotLookUp.Enums;
using PilotLookUp.Objects;
using Ascon.Pilot.Bim.SDK.ModelStorage;

namespace PilotLookUp.Contracts
{
    public class StartViewInfo
    {
        public PagesName PageName{ get; set; }
        public ObjectSet SelectedObject { get; set; }
        public IModelStorage ModelStorage { get; set; }
    }
}
