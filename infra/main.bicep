param location string = 'southeastasia'
param appName string = 'profesi-jemaat'

@description('Container image. The default placeholder is replaced by the first GitHub Actions deploy.')
param image string = 'mcr.microsoft.com/dotnet/samples:aspnetapp'

@secure()
param dbConnectionString string

param adminEmail string

@secure()
param adminPassword string

@secure()
param resendApiKey string

@description('Sender of the login code emails, e.g. "Profesi Jemaat <noreply@example.com>". The domain must be verified in Resend.')
param resendFrom string

param registryUsername string = ''

@secure()
param registryPassword string = ''

var isPlaceholder = image == 'mcr.microsoft.com/dotnet/samples:aspnetapp'
var useRegistry = !empty(registryUsername)

var baseSecrets = [
  {
    name: 'db-connection'
    value: dbConnectionString
  }
  {
    name: 'admin-password'
    value: adminPassword
  }
  {
    name: 'resend-api-key'
    value: resendApiKey
  }
]
var registrySecrets = useRegistry ? [
  {
    name: 'registry-password'
    value: registryPassword
  }
] : []

resource environment 'Microsoft.App/managedEnvironments@2024-03-01' = {
  name: '${appName}-env'
  location: location
  properties: {
    workloadProfiles: [
      {
        name: 'Consumption'
        workloadProfileType: 'Consumption'
      }
    ]
  }
}

resource app 'Microsoft.App/containerApps@2024-03-01' = {
  name: appName
  location: location
  properties: {
    managedEnvironmentId: environment.id
    workloadProfileName: 'Consumption'
    configuration: {
      activeRevisionsMode: 'Single'
      ingress: {
        external: true
        targetPort: 8080
        allowInsecure: false
        transport: 'auto'
      }
      secrets: concat(baseSecrets, registrySecrets)
      registries: useRegistry ? [
        {
          server: 'ghcr.io'
          username: registryUsername
          passwordSecretRef: 'registry-password'
        }
      ] : []
    }
    template: {
      containers: [
        {
          name: appName
          image: image
          resources: {
            cpu: json('0.25')
            memory: '0.5Gi'
          }
          env: [
            {
              name: 'ConnectionStrings__Default'
              secretRef: 'db-connection'
            }
            {
              name: 'Admin__Email'
              value: adminEmail
            }
            {
              name: 'Admin__Password'
              secretRef: 'admin-password'
            }
            {
              name: 'Resend__ApiKey'
              secretRef: 'resend-api-key'
            }
            {
              name: 'Resend__From'
              value: resendFrom
            }
          ]
          probes: isPlaceholder ? [] : [
            {
              type: 'Liveness'
              httpGet: {
                path: '/api/health'
                port: 8080
              }
              initialDelaySeconds: 10
            }
            {
              type: 'Readiness'
              httpGet: {
                path: '/api/health'
                port: 8080
              }
              initialDelaySeconds: 5
            }
          ]
        }
      ]
      scale: {
        minReplicas: 0
        maxReplicas: 1
        rules: [
          {
            name: 'http'
            http: {
              metadata: {
                concurrentRequests: '20'
              }
            }
          }
        ]
      }
    }
  }
}

output fqdn string = app.properties.configuration.ingress.fqdn
