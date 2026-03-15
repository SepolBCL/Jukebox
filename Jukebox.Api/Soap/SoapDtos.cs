using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Jukebox.Api.Soap
{
    [DataContract]
    public class EnvironmentSoapDto
    {
        [DataMember]
        public Guid EnvironmentId { get; set; }

        [DataMember]
        public string Name { get; set; } = string.Empty;

        [DataMember]
        public string? Description { get; set; }

        [DataMember]
        public string? City { get; set; }
    }

    [DataContract]
    public class MusicSoapDto
    {
        [DataMember]
        public Guid MusicId { get; set; }

        [DataMember]
        public string Title { get; set; } = string.Empty;

        [DataMember]
        public string? Artist { get; set; }

        [DataMember]
        public string? Album { get; set; }

        [DataMember]
        public DateTime? ReleaseDate { get; set; }
    }

    [DataContract]
    public class SensorReadingSoapDto
    {
        [DataMember]
        public long ReadingId { get; set; }

        [DataMember]
        public Guid EnvironmentId { get; set; }

        [DataMember]
        public DateTime Timestamp { get; set; }

        [DataMember]
        public decimal? Temperature { get; set; }

        [DataMember]
        public decimal? Humidity { get; set; }

        [DataMember]
        public decimal? Light { get; set; }
    }

    /// <summary>
    /// Informação de meteorologia para SOAP (equivalente ao WeatherInfoDto).
    /// </summary>
    [DataContract]
    public class WeatherInfoSoapDto
    {
        [DataMember]
        public string Provider { get; set; } = string.Empty;

        [DataMember]
        public string City { get; set; } = string.Empty;

        [DataMember]
        public decimal? MinTemperatureC { get; set; }

        [DataMember]
        public decimal? MaxTemperatureC { get; set; }

        [DataMember]
        public decimal? PrecipitationProbability { get; set; }

        [DataMember]
        public int? WeatherTypeId { get; set; }

        [DataMember]
        public string? WeatherDescription { get; set; }
    }

    /// <summary>
    /// Estado de ambiente para SOAP (equivalente ao EnvironmentStatusDto).
    /// </summary>
    [DataContract]
    public class EnvironmentStatusSoapDto
    {
        [DataMember]
        public Guid EnvironmentId { get; set; }

        [DataMember]
        public string Name { get; set; } = string.Empty;

        [DataMember]
        public string? City { get; set; }

        [DataMember]
        public DateTime? LastReadingTimestamp { get; set; }

        [DataMember]
        public decimal? Temperature { get; set; }

        [DataMember]
        public decimal? Humidity { get; set; }

        [DataMember]
        public decimal? Light { get; set; }

        /// <summary>
        /// Informação de meteorologia vinda do IPMA, quando disponível.
        /// </summary>
        [DataMember]
        public WeatherInfoSoapDto? ExternalWeather { get; set; }

        /// <summary>
        /// Mensagem informativa em caso de falha na obtenção de dados do IPMA
        /// (por exemplo, cidade inválida ou erro de rede).
        /// </summary>
        [DataMember]
        public string? ExternalWeatherMessage { get; set; }
    }

    /// <summary>
    /// Representa um objeto de transferência de dados para atualizar informações de ambiente via solicitações SOAP.
    /// </summary>
    /// <remarks>Este tipo é usado para especificar os campos a serem atualizados para um ambiente. Qualquer propriedade definida como
    /// <see langword="null"/> deixará o valor correspondente inalterado no ambiente de destino.</remarks>
    [DataContract]
    public class EnvironmentUpdateRequestSoapDto
    {
        [DataMember]
        public string? Name { get; set; }

        [DataMember]
        public string? Description { get; set; }

        [DataMember]
        public string? City { get; set; }
    }

    /// <summary>
    /// Representa o resultado de uma operação de atualização de ambiente, incluindo o estado de sucesso, uma mensagem opcional e
    /// os detalhes do ambiente atualizado.
    /// </summary>
    /// <remarks>Este objeto de transferência de dados é normalmente usado como resposta para operações de serviço de atualização de ambiente.
    /// Ele fornece informações sobre se a atualização foi bem-sucedida, qualquer estado ou mensagem de erro relevante
    /// e os dados do ambiente atualizado, se disponíveis.</remarks>
    [DataContract]
    public class UpdateEnvironmentResultSoapDto
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string? Message { get; set; }

        [DataMember]
        public EnvironmentSoapDto? Environment { get; set; }
    }

    /// <summary>
    /// Representa um pedido para criar um novo ambiente utilizando a API SOAP.
    /// </summary>
    /// <remarks>Este objeto de transferência de dados contém a informação necessária para criar um ambiente,
    /// incluindo o seu nome, descrição e cidade associada.</remarks>
    [DataContract]
    public class EnvironmentCreateRequestSoapDto
    {
        [DataMember]
        public string? Name { get; set; }

        [DataMember]
        public string? Description { get; set; }

        [DataMember]
        public string? City { get; set; }
    }

    /// <summary>
    /// Representa o resultado de uma operação de criação de ambiente, incluindo o estado de sucesso, uma mensagem opcional e os
    /// detalhes do ambiente criado.
    /// </summary>
    /// <remarks>Este objeto de transferência de dados é tipicamente devolvido por serviços SOAP para comunicar o resultado de um
    /// pedido de criação de ambiente. Fornece informação sobre se a operação foi bem-sucedida, qualquer mensagem relevante
    /// e os detalhes do ambiente recém-criado, caso tenha havido sucesso.</remarks>
    [DataContract]
    public class CreateEnvironmentResultSoapDto
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string? Message { get; set; }

        [DataMember]
        public EnvironmentSoapDto? Environment { get; set; }
    }

    /// <summary>
    /// Representa o resultado de um pedido para eliminar um ambiente, incluindo o estado da operação, uma mensagem opcional
    /// e o identificador do ambiente eliminado.
    /// </summary>
    /// <remarks>Este objeto de transferência de dados é tipicamente utilizado em respostas de serviços SOAP para comunicar o resultado
    /// de uma operação de eliminação de ambiente. A propriedade <see cref="Success"/> indica se a eliminação foi
    /// bem-sucedida. Se a operação falhar, a propriedade <see cref="Message"/> pode conter detalhes adicionais sobre a
    /// falha.</remarks>
    [DataContract]
    public class DeleteEnvironmentResultSoapDto
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string? Message { get; set; }

        [DataMember]
        public Guid? DeletedEnvironmentId { get; set; }
    }
}
