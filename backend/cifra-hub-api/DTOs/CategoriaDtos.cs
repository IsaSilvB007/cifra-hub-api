using CifraHub.Api.Enums;

namespace CifraHub.Api.DTOs;

public record CriarCategoriaDto(
    string Nome,
    TipoCategoria Tipo
);

public record AtualizarCategoriaDto(
    string Nome,
    TipoCategoria Tipo
);

public record CategoriaResponseDto(
    int Id,
    string Nome,
    TipoCategoria Tipo
);