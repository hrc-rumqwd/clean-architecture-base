pipeline {
    agent any

    environment {
        DOTNET_CLI_TELEMETRY_OPTOUT = 'true'
        DOTNET_NOLOGO = 'true'
    }

    stages {
        stage('Build & Test .NET') {
            agent {
                docker {
                    image 'mcr.microsoft.com/dotnet/sdk:10.0'
                    args '-e HOME=/tmp'
                    // Dùng chung thư mục workspace với node chính để không phải clone lại code
                    reuseNode true
                }
            }
            steps {
                sh 'dotnet restore'
                sh 'dotnet build --configuration Release --no-restore'
                sh 'dotnet test --configuration Release --no-build --verbosity normal'
                sh 'dotnet publish -c Release -o ./publish --no-build'
            }
        }
    }

    post {
        always {
            // Lúc này agent any luôn tồn tại nên cleanWs() luôn chạy được an toàn
            cleanWs()
        }
        success {
            echo 'Build và Test .NET thành công!'
        }
        failure {
            echo 'Pipeline thất bại. Vui lòng kiểm tra log lỗi.'
        }
    }
}
