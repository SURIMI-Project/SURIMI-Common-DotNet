using Microsoft.Extensions.Logging;
using VaultSharp;
using VaultSharp.Core;

namespace SURIMI.Common.Services
{
    public class VaultService(ILogger<VaultService> logger)
    {
        public void LoadVaultSecretsInEnvironmentVariables()
        {
            var vaultAddr = Environment.GetEnvironmentVariable("VAULT_ADDR");
            var vaultToken = Environment.GetEnvironmentVariable("VAULT_TOKEN");
            var vaultTopDir = Environment.GetEnvironmentVariable("VAULT_TOP_DIR");
            var vaultRelativePath = Environment.GetEnvironmentVariable("VAULT_RELATIVE_PATH");
            var vaultMount = Environment.GetEnvironmentVariable("VAULT_MOUNT");
            if (string.IsNullOrEmpty(vaultAddr) || string.IsNullOrEmpty(vaultToken) || string.IsNullOrEmpty(vaultTopDir) || string.IsNullOrEmpty(vaultRelativePath) || string.IsNullOrEmpty(vaultMount))
            {
                logger.LogWarning("Vault Addr, Token, Top Dir, Relative Path, or Mount not set in environment variables. Skipping Vault loading.");
                return;
            }
            var vaultClient = new VaultClient(new VaultClientSettings(vaultAddr, new VaultSharp.V1.AuthMethods.Token.TokenAuthMethodInfo(vaultToken)));
            // Assuming secrets are stored under "secret/data/surimi"
            var secretPath = $"{vaultTopDir}/{vaultRelativePath}";
            try
            {
                var secret = vaultClient.V1.Secrets.KeyValue.V2.ReadSecretAsync(secretPath, mountPoint: vaultMount).Result;
                foreach (var kv in secret.Data.Data)
                {
                    Environment.SetEnvironmentVariable(kv.Key, kv.Value.ToString());
                    logger.LogInformation("Loaded secret '{SecretKey}' from Vault into environment variables.", kv.Key);
                }
            }
            catch (AggregateException ex)
            {
                // Check if any inner exception is a VaultApiException with 404
                var vaultEx = ex.InnerExceptions.OfType<VaultApiException>().FirstOrDefault();
                if (vaultEx != null && vaultEx.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    logger.LogWarning(vaultEx, "Secret not found at path '{SecretPath}' on {VaultAddress}", secretPath, vaultAddr);
                }
                else
                {
                    logger.LogError(ex, "Error loading secrets from Vault (aggregate)");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading secrets from Vault");
            }
        }
    }
}
