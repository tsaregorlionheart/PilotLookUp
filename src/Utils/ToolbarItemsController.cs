using System;
using System.Linq;
using System.Windows;
using System.Collections.Generic;
using Ascon.Pilot.Bim.SDK.ModelTab;
using Ascon.Pilot.Bim.SDK.ModelViewer;
using Ascon.Pilot.Bim.SDK.ModelTab.Toolbar;
using Ascon.Pilot.Bim.SDK.ModelStorage;
using PilotLookUp.Interfaces;

namespace PilotLookUp.Utils
{
    public class ToolbarItemsController : IDisposable
    {
        private IModelTab _modelTab;
        private readonly List<IToolbarCommandItem> _toolbarCommands = new List<IToolbarCommandItem>();
        private readonly IViewFactory _viewFactory;
        private readonly IModelStorageProvider _storageProvider;

        public ToolbarItemsController(IModelTab modelTab, IViewFactory viewFactory, IModelStorageProvider storageProvider)
        {
            _modelTab = modelTab;
            _viewFactory = viewFactory;
            _storageProvider = storageProvider;
        }

        public void AddToolbarItems()
        {
            var toolbarCommands = new List<IToolbarCommandItem>();
            var toolBarManager = _modelTab.GetToolbarManager();

            var lookModelButton = AddLookModelButton(toolBarManager);
            toolbarCommands.Add(lookModelButton);

            _toolbarCommands.AddRange(toolbarCommands);
        }

        public IModelViewer ModelViewer { get; private set; }

        private IToolbarButtonItem AddLookModelButton(IToolbarManager toolBarManager)
        {
            var buttonItem = toolBarManager.AddToolbarButtonItem(toolBarManager.GetItems().Count());
            buttonItem.Title = "LookModel";
            buttonItem.IsEnabled = false;
            buttonItem.IsTitleVisible = true;
            buttonItem.Tooltip = "Просмотр модели";
            buttonItem.OnClick = () => OnLookModelClick();

            return buttonItem;
        }

        private void OnLookModelClick()
        {
            try
            {
                if (ModelViewer == null)
                {
                    MessageBox.Show("Модель не загружена", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем IModelStorage для текущей модели
                var modelStorage = _storageProvider.GetStorage(ModelViewer.ModelId);
                if (modelStorage == null)
                {
                    MessageBox.Show("Не удалось получить доступ к хранилищу модели", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Открываем окно просмотра модели
                _viewFactory.LookModel(modelStorage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии модели: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void OnModelLoaded(IModelViewer modelViewer)
        {
            if (_modelTab?.Id != modelViewer.TabId)
                return;

            ModelViewer = modelViewer;
            _toolbarCommands.ForEach(x => x.IsEnabled = true);
        }

        public void OnModelClosed(IModelViewer modelViewer)
        {
            if (_modelTab?.Id != modelViewer.TabId)
                return;

            ModelViewer = null;
            _toolbarCommands.ForEach(x => x.IsEnabled = false);
        }

        public void Dispose()
        {
            _toolbarCommands.Clear();
            _modelTab = null;
        }
    }
}
