using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialApp
{
    internal class User
    {
        public String UserName
        {
            get; set;
        }
        public List<String> Friends
        {
            get; private set;
        }
        public User(String username, List<String> Friends)
        {
            this.UserName = username;
            this.Friends = Friends;
        }
        public bool AddFriend(String friendName) {
            if (friendName != null && !Friends.Contains(friendName) {
                Console.WriteLine("Success!");
                Friends.Add(friendName);
            }
            return false;
        }
        public bool RemoveFriend(String friendName)
        {
            if (Friends.Contains(friendName))
            {
                Friends.Remove(friendName);
                Console.WriteLine("success!");
                return true;
            }
            return false;
        }
        public void PrintFriends()
        {
            for (int i = 0; i < Friends.Count; i++)
            {
                Console.WriteLine("this user name friend is: " + Friends[i]);
            }
        }
        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> Myfriends = new Dictionary<string, List<string>>();
            foreach (var friend in Friends)
            {
                if (network.ContainsKey(friend))
                    Myfriends.Add(friend, network[friend].Friends);
            }
            return Myfriends;
        }
    }
}
