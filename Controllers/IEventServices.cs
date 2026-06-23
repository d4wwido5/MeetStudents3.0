using MeetStudents3._0.Controllers.CONTRACTS;
using System;
using System.Collections.Generic;

namespace MeetStudents3._0.Controllers
{
    internal interface IEventServices
    {
        /// <summary>
        /// zwraca listę nagłówków eventów [MS_Event_Header]
        /// </summary>
        /// <param name="sortExpression"></param>
        /// <param name="iD"></param>
        /// <param name="searchKeys"></param>
        /// <param name="name"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        List<EventHeader> GetEventsList(string sortExpression, int iD, string searchKeys, string name, string userID);

        /// <summary>
        /// zlicza ilość rekordów z listy eventów [MS_Event_Header]
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="searchKeys"></param>
        /// <param name="name"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        int CountEventsList(int iD, string searchKeys, string name, string userID);
    }
}
