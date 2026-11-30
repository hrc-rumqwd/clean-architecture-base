pipeline {
    // Run entire pipeline inside container that hold .NET SDK
    // The agent block works similar to 'container:' in Github Actions. It helps separate the build environment from the host
    agent {
        docker {
            image 'mcr.microsoft.com/dotnet/sdk:8.0'
            // Approve write permission in tmp folder for Nuget cache (permission denied error)
            args '-e Home=/tmp'
        }
    }

    environment {
        DOTNET_CLI_TELEMETRY_OPTOUT = 'true'
        DOTNET_NOLOGO = 'true'
    }

    // Stages -> stage -> steps has the same structure `jobs` -> `steps` in `.github/workflows/dotnet.yml`
    stages {
        stage('Restore') {
            steps {
                echo 'Loading Nuget packages...'
                sh 'dotnet restore'
            }
        }

        stage ('Build') {
            steps {
                echo 'Building project...'
                sh 'dotnet build --configuration Release --no-restore'
            }
        }

        // Test phase
        // stage ('Test') {
        //     steps {
        //         echo 'Unit test running...'
        //         sh 'dotnet test --configuration Release --no-build --verbosity normal'
        //     }
        // }

        stage ('Publish') {
            steps {
                echo 'Conternizing application...'
                sh 'dotnet publish -c Release -o ./publish --no-build'
            }
        }
    }

    // `post` block hass the same condition statement in Github Actions, such as `if: always()`, `if: success()`, `if: failure()` 
    post {
        always {
            // Clean build directory after executing
            cleanWs()
        }
        success {
            echo 'Build and test project successfully!'
        }
        failure {
            echo 'Pipeline failed. Please check the console output for more details.'
        }
    }

}
