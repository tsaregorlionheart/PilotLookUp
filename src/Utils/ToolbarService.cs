using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Ascon.Pilot.Bim.SDK.ModelTab;
using Ascon.Pilot.Bim.SDK.ModelStorage;
using Ascon.Pilot.Bim.SDK.ModelViewer;
using Ascon.Pilot.SDK;
using PilotLookUp.Interfaces;
using PilotLookUp.Model;

namespace PilotLookUp.Utils
{
    [Export]
    public class ToolbarService
    {
        private readonly IViewFactory _viewFactory;
        private readonly IModelStorageProvider _storageProvider;
        private readonly Dictionary<Guid, ToolbarItemsController> _controllers = new Dictionary<Guid, ToolbarItemsController>();

        [ImportingConstructor]
        public ToolbarService(IPilotServiceProvider serviceProvider)
        {
            // Получаем зависимости через сервис-провайдер
            var container = new ServiceContainer();
            var objectsRepository = serviceProvider.GetServices<IObjectsRepository>().FirstOrDefault();
            var tabServiceProvider = serviceProvider.GetServices<ITabServiceProvider>().FirstOrDefault();
            var pilotDialogService = serviceProvider.GetServices<IPilotDialogService>().FirstOrDefault();

            if (objectsRepository != null && tabServiceProvider != null && pilotDialogService != null)
            {
                var serviceContainer = container.CreateContainer(objectsRepository, tabServiceProvider, pilotDialogService);
                _viewFactory = serviceContainer.GetInstance<IViewFactory>();
            }

            _storageProvider = serviceProvider.GetServices<IModelStorageProvider>().FirstOrDefault();
        }

        public void RegisterToolbarForModelTab(IModelTab modelTab)
        {
            if (_viewFactory != null && _storageProvider != null)
            {
                var controller = new ToolbarItemsController(modelTab, _viewFactory, _storageProvider);
                controller.AddToolbarItems();
                _controllers[modelTab.Id] = controller;
            }
        }

        public void UnregisterToolbarForModelTab(Guid tabId)
        {
            if (_controllers.TryGetValue(tabId, out var controller))
            {
                controller.Dispose();
                _controllers.Remove(tabId);
            }
        }

        public void OnModelLoaded(IModelViewer modelViewer)
        {
            if (_controllers.TryGetValue(modelViewer.TabId, out var controller))
            {
                controller.OnModelLoaded(modelViewer);
            }
        }

        public void OnModelClosed(IModelViewer modelViewer)
        {
            if (_controllers.TryGetValue(modelViewer.TabId, out var controller))
            {
                controller.OnModelClosed(modelViewer);
            }
        }
    }
}
