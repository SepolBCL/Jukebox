using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Jukebox.Api.Soap
{
    /// <summary>
    /// Contrato SOAP que expõe operações de leitura/pesquisa da Jukebox
    /// para integração com sistemas externos (Smart Environments / IoT).
    /// </summary>
    [ServiceContract]
    public interface IJukeboxSoapService
    {
        /// <summary>
        /// Obtém o estado simplificado de um ambiente: dados básicos + última leitura de sensores (se existir).
        /// </summary>
        /// <param name="environmentId">ID do ambiente.</param>
        [OperationContract]
        Task<EnvironmentStatusSoapDto?> GetEnvironmentStatusAsync(Guid environmentId);

        /// <summary>
        /// Obtém as últimas N leituras de sensores de um ambiente.
        /// </summary>
        /// <param name="environmentId">ID do ambiente.</param>
        /// <param name="count">Número máximo de leituras a devolver.</param>
        [OperationContract]
        Task<List<SensorReadingSoapDto>> GetLatestReadingsAsync(Guid environmentId, int count);

        /// <summary>
        /// Pesquisa ambientes pelo nome (match parcial, case-insensitive).
        /// </summary>
        /// <param name="name">Texto a procurar no nome do ambiente.</param>
        [OperationContract]
        Task<List<EnvironmentSoapDto>> SearchEnvironmentsByNameAsync(string name);

        /// <summary>
        /// Pesquisa músicas pelo título (match parcial, case-insensitive).
        /// </summary>
        /// <param name="title">Texto a procurar no título da música.</param>
        [OperationContract]
        Task<List<MusicSoapDto>> SearchMusicsByTitleAsync(string title);

        /// <summary>
        /// Pesquisa músicas pelo nome do artista (match parcial, case-insensitive).
        /// </summary>
        /// <param name="artistName">Texto a procurar no nome do artista.</param>
        [OperationContract]
        Task<List<MusicSoapDto>> SearchMusicsByArtistAsync(string artistName);

        /// <summary>
        /// Atualiza o ambiente especificado com as novas configurações de forma assíncrona.
        /// </summary>
        /// <remarks>Esta operação é realizada de forma assíncrona e pode demorar a ser concluída, dependendo do
        /// tamanho e da complexidade da atualização do ambiente.</remarks>
        /// <param name="environmentId">O identificador único do ambiente a ser atualizado.</param>
        /// <param name="update">Um objeto que contém os valores de configuração atualizados para o ambiente. Não pode ser<see langword="null"/>.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an <see
        /// cref="UpdateEnvironmentResultSoapDto"/> Descrever o resultado da operação de atualização.</returns>
        [OperationContract]
        Task<UpdateEnvironmentResultSoapDto> UpdateEnvironmentAsync(
            Guid environmentId,
            EnvironmentUpdateRequestSoapDto update
            );

        /// <summary>
        /// Cria um novo ambiente com os valores fornecidos.
        /// </summary>
        /// <remarks>Se o campo <c>Name</c> não for fornecido ou vier vazio, a operação falha e devolve
        /// um resultado com <see langword="Success"/> definido como <see langword="false"/>. Campos opcionais vazios
        /// (por exemplo, <c>&lt;City&gt;&lt;/City&gt;</c>) são ignorados e não são persistidos (ficam <see langword="null"/>).</remarks>
        /// <param name="create">Um <see cref="EnvironmentCreateRequestSoapDto"/> com os dados do novo ambiente.</param>
        /// <returns>Um <see cref="CreateEnvironmentResultSoapDto"/> que indica se a criação foi bem-sucedida. Se for bem-sucedida,
        /// o resultado inclui os dados do ambiente criado; caso contrário, contém uma mensagem de erro.</returns>
        [OperationContract]
        Task<CreateEnvironmentResultSoapDto> CreateEnvironmentAsync(EnvironmentCreateRequestSoapDto create);

        /// <summary>
        /// Remove (apaga) o ambiente especificado.
        /// </summary>
        /// <remarks>Se o <paramref name="environmentId"/> não corresponder a um ambiente existente, a operação falha e devolve
        /// um resultado com <see langword="Success"/> definido como <see langword="false"/>.</remarks>
        /// <param name="environmentId">O identificador único do ambiente a remover. Não pode ser <see cref="Guid.Empty"/>.</param>
        /// <returns>Um <see cref="DeleteEnvironmentResultSoapDto"/> que indica se a remoção foi bem-sucedida. Se for bem-sucedida,
        /// o resultado inclui o identificador do ambiente removido; caso contrário, contém uma mensagem de erro.</returns>
        [OperationContract]
        Task<DeleteEnvironmentResultSoapDto> DeleteEnvironmentAsync(Guid environmentId);

    }
}
