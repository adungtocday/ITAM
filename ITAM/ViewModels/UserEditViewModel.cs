using ITAM.Core.Interfaces;
using ITAM.Core.Models;
using System.Threading.Tasks;
using System.Windows.Input;
using ITAM.ViewModels.Commands;

namespace ITAM.ViewModels
{
    public class UserEditViewModel : ViewModelBase
    {
        private readonly IUserService _userService;
        private User _currentUser;

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
            }
        }

        public string Password { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

       

        public UserEditViewModel(IUserService userService)
        {
            _userService = userService;
            CurrentUser = new User(); // Mặc định là một người dùng mới

            SaveCommand = new RelayCommand(async () => await SaveUser());
            CancelCommand = new RelayCommand(Cancel);
        }

        public UserEditViewModel(IUserService userService, User user) : this(userService)
        {
            CurrentUser = user; // Trường hợp chỉnh sửa người dùng đã có
        }

        private async Task SaveUser()
        {
            if (CurrentUser.UserId == 0)
            {
                // Thêm mới người dùng
                await _userService.CreateUserAsync(CurrentUser, Password);
            }
            else
            {
                // Cập nhật người dùng
                await _userService.UpdateUserAsync(CurrentUser);
            }

            // Logic đóng cửa sổ/view
            // Ví dụ: Messenger.Default.Send(new CloseUserEditViewMessage());
        }

        private void Cancel()
        {
            // Logic đóng cửa sổ/view mà không lưu
            // Ví dụ: Messenger.Default.Send(new CloseUserEditViewMessage());
        }
    }
}