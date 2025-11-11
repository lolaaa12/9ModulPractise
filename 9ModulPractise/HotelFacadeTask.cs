using System;

namespace PatternsProject
{
 
    class RoomBookingSystem
    {
        public void BookRoom(string guest)
        {
            Console.WriteLine($"[Бронирование] Номер забронирован для гостя: {guest}");
        }

        public void CancelRoom(string guest)
        {
            Console.WriteLine($"[Бронирование] Бронирование номера для {guest} отменено");
        }
    }

    class RestaurantSystem
    {
        public void BookTable(string guest)
        {
            Console.WriteLine($"[Ресторан] Столик забронирован для: {guest}");
        }

        public void OrderFood(string guest, string food)
        {
            Console.WriteLine($"[Ресторан] {guest} заказал(а): {food}");
        }

        public void CallTaxi(string guest)
        {
            Console.WriteLine($"[Ресторан] Такси вызвано для {guest}");
        }
    }

    class EventManagementSystem
    {
        public void BookHall(string eventName)
        {
            Console.WriteLine($"[Мероприятия] Конференц-зал забронирован для: {eventName}");
        }

        public void OrderEquipment(string eventName, string equipment)
        {
            Console.WriteLine($"[Мероприятия] Заказано оборудование для {eventName}: {equipment}");
        }
    }

    class CleaningService
    {
        public void ScheduleCleaning(string room)
        {
            Console.WriteLine($"[Уборка] Уборка запланирована для номера {room}");
        }

        public void CleanNow(string room)
        {
            Console.WriteLine($"[Уборка] Срочная уборка выполнена для номера {room}");
        }
    }

    // Фасад
    class HotelFacade
    {
        private readonly RoomBookingSystem _roomBooking = new();
        private readonly RestaurantSystem _restaurant = new();
        private readonly EventManagementSystem _events = new();
        private readonly CleaningService _cleaning = new();

        // Бронирование номера с услугами ресторана и уборки
        public void BookRoomWithServices(string guest)
        {
            Console.WriteLine("\n Сценарий: Бронирование номера с рестораном и уборкой");
            _roomBooking.BookRoom(guest);
            _restaurant.OrderFood(guest, "Завтрак в номер");
            _cleaning.ScheduleCleaning("Номер гостя " + guest);
        }

        // Организация мероприятия с бронированием оборудования и номеров
        public void OrganizeEvent(string eventName)
        {
            Console.WriteLine("\nСценарий: Организация мероприятия ");
            _events.BookHall(eventName);
            _events.OrderEquipment(eventName, "Проектор и микрофоны");
            _roomBooking.BookRoom("Организаторы " + eventName);
        }

        //  Бронирование стола в ресторане с вызовом такси
        public void BookRestaurantTable(string guest)
        {
            Console.WriteLine("\n Сценарий: Бронирование стола с вызовом такси ");
            _restaurant.BookTable(guest);
            _restaurant.CallTaxi(guest);
        }

        //  Дополнительно: отмена бронирований и уборка по запросу
        public void CancelRoom(string guest)
        {
            Console.WriteLine("\n Отмена бронирования номера ");
            _roomBooking.CancelRoom(guest);
        }

        public void RequestCleaning(string room)
        {
            Console.WriteLine("\n Срочная уборка ");
            _cleaning.CleanNow(room);
        }
    }

    // 
    public class HotelFacadeTask
    {
        public static void Run()
        {
            var facade = new HotelFacade();

            facade.BookRoomWithServices("Анель");
            facade.OrganizeEvent("OP Conference 2025");
            facade.BookRestaurantTable("Анель");
            facade.CancelRoom("Анель");
            facade.RequestCleaning("Номер 39");
        }
    }
}
