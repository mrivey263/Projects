document.addEventListener('DOMContentLoaded', () => {
    const imageUpload = document.getElementById('image-upload');
    const uploadArea = document.querySelector('.upload-area');
    const animationInstructions = document.getElementById('animation-instructions');
    const animateBtn = document.getElementById('animate-btn');
    const outputArea = document.getElementById('output-area');
    const videoPlayer = document.getElementById('video-player');
    const downloadBtn = document.getElementById('download-btn');

    let uploadedImage = null;

    // Trigger file input when the upload area is clicked
    uploadArea.addEventListener('click', () => {
        imageUpload.click();
    });

    imageUpload.addEventListener('change', (event) => {
        const file = event.target.files[0];
        if (file && (file.type === 'image/jpeg' || file.type === 'image/png')) {
            uploadedImage = file;
            const reader = new FileReader();
            reader.onload = (e) => {
                uploadArea.style.border = '2px solid #007bff';
                uploadArea.querySelector('p').textContent = `Image selected: ${file.name}`;
            };
            reader.readAsDataURL(file);
        } else {
            alert('Please upload a valid JPG or PNG image.');
        }
    });

    animateBtn.addEventListener('click', () => {
        const instructions = animationInstructions.value.trim();

        if (!uploadedImage) {
            alert('Please upload an image first.');
            return;
        }

        if (instructions === '') {
            alert('Please provide animation instructions.');
            return;
        }

        // --- Veo-3 API Call Simulation ---
        // In a real application, you would send the `uploadedImage` and `instructions`
        // to your backend, which would then call the Veo-3 API.
        console.log('Sending to Veo-3 (simulated):');
        console.log('Image:', uploadedImage.name);
        console.log('Instructions:', instructions);

        // Simulate a delay for video generation
        animateBtn.textContent = 'Animating...';
        animateBtn.disabled = true;

        setTimeout(() => {
            // Once the video is "generated", display the output
            const videoUrl = 'https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerFun.mp4'; // Placeholder video
            videoPlayer.src = videoUrl;
            downloadBtn.href = videoUrl;

            outputArea.classList.remove('hidden');

            animateBtn.textContent = 'Animate Image';
            animateBtn.disabled = false;

        }, 3000); // 3-second delay to simulate processing
    });
});
