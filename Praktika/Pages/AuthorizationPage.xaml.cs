using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Praktika.Classes;
using Praktika.DBModel;
using Praktika.Pages;

namespace Praktika.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.Close();
        }

        private void BtAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Password))
                {
                    MessageBox.Show("Пожалуйста заполните логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    var a = ConnectionClass.connect.Login_Password_Stud.Where(d => d.Lodin == TxtLogin.Text && d.Password == PsPassword.Password).FirstOrDefault();
                    if (a != null)
                    {
                        var z = a.Students.FirstOrDefaultO;
                        if (a.ID_Log_Pass_Stud == a.ID_Log_Pass_Stud) //выполняем проверку данных
                        {
                            MessageBox.Show($"Добро пожаловать {z.Surname} {z.Name} {z.Patronumic}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                            //переход на другую страницу при успешной авторизации
                            NavigationService.Navigate(new StudentsPage());
                        }
                    }
                    else
                    {
                        MessageBox.Show("Логин или пароль неверный!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex) {
            MessageBox.Show($" {ex.Message}","Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            
            }
                }
            }
        }
    

