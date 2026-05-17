namespace MultimediaStreaming.DTOs;

public record PlaylistRequest(string Nome, int UsuarioID);

public record AddConteudoRequest(int ConteudoID);
