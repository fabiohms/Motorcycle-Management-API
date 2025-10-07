namespace MotorcycleManagementApi.Infrastructure.Redis;

public class RedisOptions
{
    public string Configuration { get; set; } = "localhost:6379"; // e.g. "localhost:6379,abortConnect=false"
    public string NotificationsListKey { get; set; } = "motorcycle:notifications";
}
