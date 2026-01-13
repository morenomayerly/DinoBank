using DinoBank.Domain.User;
using Newtonsoft.Json;

namespace DinoBank.Persistence.Database
{
    public class DataBaseService : IDataBaseService
    {

        private static string route = Path.Combine(Path.GetDirectoryName(Environment.CurrentDirectory), "DinoBank.Persistence", "Files");



        public List<UserEntity> GetAll()
        {
            if (!File.Exists(route))
                return new List<UserEntity>();

            var json = File.ReadAllText(route);

            return JsonConvert.DeserializeObject<List<UserEntity>>(json)
                   ?? new List<UserEntity>();
        }



        public bool create(UserEntity User)
        {
            var file = Path.Combine(route, "User.JSON");
            using (StreamReader r = new StreamReader(file))
            {
                var json = r.ReadToEnd();
                r.Close();
                var listUser = JsonConvert.DeserializeObject<List<UserEntity>>(json) ?? new List<UserEntity>();

                User.Id = listUser.Count + 1;

                listUser.Add(User);

                json = JsonConvert.SerializeObject(listUser, Formatting.Indented);
                File.WriteAllText(file, json);
                return true;
            }
        }
        public bool Update(UserEntity User)
        {
            var file = Path.Combine(route, "User.JSON");
            using (StreamReader r = new StreamReader(file))
            {
                var json = r.ReadToEnd();
                r.Close();
                var listUser = JsonConvert.DeserializeObject<List<UserEntity>>(json);

                if (listUser == null || listUser.Count == 0)
                    return false;

                var index = listUser.FindIndex(x => x.Id == User.Id);

                if (index != -1)
                {
                    listUser[index] = User;

                    json = json = JsonConvert.SerializeObject(listUser, Formatting.Indented);
                    File.WriteAllText(file, json);
                    return true;
                }

                return false;
            }
        }
        public bool Dalate(int id)
        {
            var file = Path.Combine(route, "User.JSON");
            using (StreamReader r = new StreamReader(file))
            {
                var json = r.ReadToEnd();
                r.Close();
                var listUser = JsonConvert.DeserializeObject<List<UserEntity>>(json);

                if (listUser == null || listUser.Count == 0)
                    return false;

                bool remove = listUser.RemoveAll(x => x.Id == id) > 0;
                if (remove)
                {
                    json = json = JsonConvert.SerializeObject(listUser, Formatting.Indented);
                    File.WriteAllText(file, json);

                }

                return remove;
            }
        }
    }
}
