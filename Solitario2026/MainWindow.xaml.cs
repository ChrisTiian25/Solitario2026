using System;
using System.Windows;
using System.Windows.Input;
using System.Collections.ObjectModel;
using Solitario2026.Models;
using Solitario2026.ViewModels;

namespace Solitario2026
{
    public partial class MainWindow : Window
    {
        private Point startPoint;
        private bool isDragging;

        public MainWindow()
        {
            InitializeComponent();

            if (DataContext is MainViewModel vm)
            {
                vm.PlayerWon += MainViewModel_PlayerWon;
            }
        }
        private void TestVictory_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                var victoryWindow = new VictoryWindow(vm);
                victoryWindow.Owner = this;
                victoryWindow.ShowDialog();
            }
        }

        private void MainViewModel_PlayerWon(object? sender, EventArgs e)
        {
            if (sender is MainViewModel vm)
            {
                var victoryWindow = new VictoryWindow(vm);
                victoryWindow.Owner = this;
                victoryWindow.ShowDialog();
            }
        }

        private void MenuEsci_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                BtnMaximizeRestore_Click(sender, e);
            else
                DragMove();
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximizeRestore_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
                SystemCommands.RestoreWindow(this);
            else
                SystemCommands.MaximizeWindow(this);
        }
        private void Card_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(null);
        }

        private void Card_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed || isDragging)
                return;

            Point currentPosition = e.GetPosition(null);
            Vector diff = startPoint - currentPosition;
            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                if (sender is FrameworkElement fe && fe.DataContext is Card card && card.IsFaceUp)
                {
                    isDragging = true;
                    DataObject dragData = new DataObject("CardFormat", card);
                    DragDrop.DoDragDrop(fe, dragData, DragDropEffects.Move);
                    isDragging = false;
                }
            }
        }

        private void Tableau_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("CardFormat")) return;

            Card? draggedCard = e.Data.GetData("CardFormat") as Card;
            ObservableCollection<Card>? destinationColumn = ((FrameworkElement)sender).DataContext as ObservableCollection<Card>;
            MainViewModel? viewModel = this.DataContext as MainViewModel;

            if (draggedCard != null && destinationColumn != null && viewModel != null)
            {
                viewModel.MoveToTableau(draggedCard, destinationColumn);
            }
        }

        private void Foundation_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("CardFormat")) return;

            if (e.Data.GetData("CardFormat") is not Card draggedCard) return;

            if (this.DataContext is MainViewModel viewModel)
            {
                viewModel.MoveToFoundationCommand.Execute(draggedCard);
            }
        }
    }
}