using MeetStudents3._0.Controllers.CONTRACTS;
using System;

namespace MeetStudents3._0.Controllers
{
    internal interface IUserServices
    {
        /// <summary>
        /// metoda sprawdza login i hasło użytkownika do logowania
        /// </summary>
        /// <param name="login"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>        
        int CheckUserPassword(string login, string password);

        /// <summary>
        /// dodaje nowego użytkownika
        /// </summary>
        /// <param name="login"></param>
        /// <param name="password"></param>
        /// <exception cref="Exception"></exception>
        void AddNewUserAccount(string login, string password, string email);

        /// <summary>
        /// pobiera dane o użytkowniku
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="login"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        Users GetUserInfo(int userId, string login);
    }
}
