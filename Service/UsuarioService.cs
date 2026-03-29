using MongoDB.Driver;
using UsuarioApi.Models;

namespace UsuarioApi.Service {

    public class UsuarioService {
        private readonly IMongoCollection<Usuario> _usuarios;

        public UsuarioService(IConfiguration config) {
            var client = new MongoClient(config["MongoDbSettings:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDbSettings:DatabaseName"]);
            _usuarios = database.GetCollection<Usuario>(config["MongoDbSettings:CollectionName"]);
        }

        public async Task<List<Usuario>> GetAsync() => await _usuarios.Find(_ => true).ToListAsync();

        public async Task<Usuario> GetByEmailAsync(string email) => await _usuarios.Find(u => u.Email == email).FirstOrDefaultAsync();

        public async Task CreateAsync(Usuario usuario) => await _usuarios.InsertOneAsync(usuario);

        public async Task UpdateAsync(string email, Usuario newUser) {
            
            var existingUser = await GetByEmailAsync(email);
            if (existingUser == null) return;

            newUser.Id = existingUser.Id;

            await _usuarios.ReplaceOneAsync(u => u.Email == email, newUser);   
        }

        public async Task DeleteAsync(string email) => await _usuarios.DeleteOneAsync(u => u.Email == email);
    }
}
