
using GuestBookMiniProject;
using System.Xml.Schema;



DisplayData.DisplayTitleCard();

DisplayData.DisplayUserGreeting();

var (guests, totalGuests) = DataCollection.GetAllGuests();

DisplayData.DisplayGuests(guests);

//print the total number of guests
DisplayData.DisplayGuestCount(totalGuests);