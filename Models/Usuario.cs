using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace UsuarioApi.Models {

    public class Usuario {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public required string Nome { get; set; }
        public required string Email { get; set; }
        public required string Senha { get; set; }
        public required string CodigoPessoa { get; set; }
        public required string LembreteSenha { get; set; }
        public required int Idade { get; set; }
        public required string Sexo { get; set; }
    }
}

