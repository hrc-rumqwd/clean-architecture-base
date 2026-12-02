pipeline {
    agent any

    environment {
        DOTNET_CLI_TELEMETRY_OPTOUT = 'true'
        DOTNET_NOLOGO = 'true'
        IMAGE_NAME = 'my-clean-architecture:latest'
        APP_NAME = 'my-clean-architecture-app'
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

        // Method: Build image internally and push to Docker Hub, then deploy to server
        // stage('Build & Push Docker Image') {
        //     steps {
        //         script {
        //             withCredentials([usernamePassword(
        //                 credentialsId: 'docker-hub-creds',
        //                 usernameVariable: 'DOCKER_USER',
        //                 passwordVariable: 'DOCKER_PASS'
        //             )]) {
        //                 sh 'echo $DOCKER_PASS | docker login -u $DOCKER_USER --password-stdin'
        //                 sh 'docker build -t ${DOCKER_USER}/my-clean-architecture:${BUILD_NUMBER} .'
        //                 sh 'docker push ${DOCKER_USER}/my-clean-architecture:${BUILD_NUMBER}'
        //             }
        //         }
        //     }
        // }

        // stage ('Deploy to Server') {
        //     steps {
        //         sshagent(credentials: ['prod-server-ssh']) {
        //             sh """
        //                 ssh -o StrictHostKeyChecking=no user@your-server-ip '
        //                     docker pull your-docker-user/clean-arch-api:${BUILD_NUMBER} &&
        //                     docker stop clean-arch-api || true &&
        //                     docker rm clean-arch-api || true &&
        //                     docker run -d --name clean-arch-api -p 80:8080 --restart always your-docker-user/clean-arch-api:${BUILD_NUMBER}
        //                 '
        //             """
        //         }
        //     }
        // }

        // Method: Build image on server directly, then deploy
        stage('Build application image') {
            steps {
                sh "docker build -t ${IMAGE_NAME} ."

                // Stop current instance if running, and then remove
                sh "docker stop ${APP_NAME} || true"
                sh "docker rm ${APP_NAME} || true"
            }
        }

        stage('Run an instance of built image') {
            steps {
                sh """
                    docker run -d \
                    --name ${APP_NAME} \
                    -p 5000:8080 ${IMAGE_NAME} \
                    -e ASPNEZTCORE_ENVIRONMENT=Production \
                    --restart unless-stopped \
                    ${IMAGE_NAME}
                """

                sh 'docker image prune -f'  // Clean up dangling images to save space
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
