using ITAM.Core.Interfaces;
using ITAM.Core.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ITAM.ViewModels.Commands;

namespace ITAM.ViewModels
{
    public class UserManagementViewModel : ViewModelBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;
        private ObservableCollection<User> _users;
        private User _selectedUser;

        public ObservableCollection<User> Users
        {
            get => _users;
            set
            {
                _users = value;
                OnPropertyChanged();
            }
        }

        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged();
                ((RelayCommand)EditUserCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteUserCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand LoadUsersCommand { get; }
        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand DeleteUserCommand { get; }

        public UserManagementViewModel(IUserService userService, IAuthService authService)
        {
            _userService = userService;
            _authService = authService;

            LoadUsersCommand = new RelayCommand(async () => await LoadUsers());
            AddUserCommand = new RelayCommand(AddUser);
            EditUserCommand = new RelayCommand(EditUser, CanExecuteEditOrDelete);
            DeleteUserCommand = new RelayCommand(async () => await DeleteUser(), CanExecuteEditOrDelete);

            // Load users khi khởi tạo ViewModel
            Task.Run(async () => await LoadUsers());
        }

        private async Task LoadUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            Users = new ObservableCollection<User>(users);
        }

        private void AddUser()
        {
            // Logic để mở View hoặc cửa sổ mới để thêm người dùng
            // Có thể sử dụng một Message Bus hoặc event để thông báo cho View
            // Ví dụ: Messenger.Default.Send(new OpenUserEditViewMessage(new User()));
        }

        private void EditUser()
        {
            // Logic để mở View hoặc cửa sổ mới để chỉnh sửa người dùng đã chọn
            // Ví dụ: Messenger.Default.Send(new OpenUserEditViewMessage(SelectedUser));
        }

        private async Task DeleteUser()
        {
            if (SelectedUser != null)
            {
                // Thực hiện xóa và cập nhật lại danh sách
                await _userService.DeleteUserAsync(SelectedUser.UserId);
                await LoadUsers();
            }
        }

        private bool CanExecuteEditOrDelete()
        {
            return SelectedUser != null;
        }
    }
}