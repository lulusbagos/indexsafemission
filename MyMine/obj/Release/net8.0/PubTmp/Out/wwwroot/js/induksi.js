document.addEventListener('DOMContentLoaded', () => {

    // ==== PUSAT DATA TERJEMAHAN ====
    const translations = {
        'in': {
            pageTitle: "Safety Induction - PT Indexim Coalindo", mainTitle: "PT INDEXIM COALINDO", mainSubtitle: "Selesaikan video induksi untuk membuka kuis.",
            popupStillWatchingTitle: "Apakah Anda Masih di Sini?", popupStillWatchingBody: "Tekan tombol untuk melanjutkan video.", popupStillWatchingButton: "Saya Masih Menonton",
            quizTitle: "Kuis Pengetahuan Keselamatan", quizSubtitle: "Harap periksa data Anda sebelum memulai kuis.", submitQuizButton: "Kirim Jawaban",
            welcomeMessage: "Selamat Datang",
            regulationTitle: "Tata Tertib Sebelum Pelaksanaan Induksi",
            regulationText: `<h4>1. Fokus dan Disiplin</h4><ul><li>Seluruh peserta diwajibkan mengikuti proses induksi dengan penuh keseriusan dan perhatian.</li><li>Selama pemutaran video berlangsung, peserta diminta untuk fokus menyimak seluruh video.</li></ul><h4>2. Ketentuan Pemutaran Video</h4><ul><li>Video induksi wajib ditonton secara keseluruhan dari awal hingga akhir tanpa terkecuali.</li><li>Peserta diperkenankan menggunakan fitur pause hanya untuk memberikan waktu dalam mencatat atau memahami informasi penting.</li><li>Fitur skip maupun fast forward tidak tersedia guna memastikan seluruh peserta menerima materi secara utuh.</li></ul><h4>3. Pencatatan Materi</h4><ul><li>Peserta dianjurkan untuk mencatat setiap poin penting yang disampaikan dalam video.</li><li>Perhatian khusus perlu diberikan pada aspek teknis, prosedur operasional, serta simbol-simbol keselamatan kerja yang ditampilkan.</li></ul><h4>4. Tes dan Evaluasi Pemahaman</h4><ul><li>Setelah seluruh materi selesai diputar, peserta akan diminta mengikuti tes atau kuis singkat.</li><li>Tes ini berfungsi sebagai sarana evaluasi tingkat pemahaman peserta terhadap materi yang telah disampaikan.</li></ul><p>Dengan melanjutkan, Anda setuju untuk mengikuti sesi induksi keselamatan ini dengan saksama. Anda diwajibkan untuk menonton seluruh video tanpa melewatinya. Suara pada video tidak dapat dimatikan. Setelah video selesai, Anda harus menjawab semua pertanyaan kuis dengan benar (nilai 100) untuk dapat menyelesaikan induksi ini. Jika gagal, Anda harus mengulang kuis hingga berhasil. Data penyelesaian Anda akan direkam oleh sistem. Gulir ke bawah untuk menyetujui.</p>`,
            agreeButton: "Setuju & Lanjutkan",
            userDataTitle: "Data Peserta", userName: "NAMA", userNik: "NIK/NRP", userCompany: "PERUSAHAAN", userDepartment: "DEPARTEMEN", userPosition: "POSISI", userEmail: "EMAIL PRIBADI", userDate: "TANGGAL PENGAJUAN",
            userDataError: "Data permit tidak ditemukan di sistem.",
            successTitle: "Induksi Selesai!", successMessage: "Selamat! Anda berhasil menyelesaikan kuis dengan nilai sempurna. Anda dapat menutup halaman ini.", closeButton: "Tutup",
            errorTitle: "Akses Ditolak", errorMessage: "Silakan melakukan pengajuan Mine Permit terlebih dahulu ke Admin Departemen Anda.",
            retryTitle: "Nilai Belum Sempurna",
            retryMessage: (score, total) => `Anda menjawab ${score} dari ${total} soal dengan benar. Jawaban yang benar telah dikunci. Silakan perbaiki jawaban Anda dan coba lagi.`,
            retryButton: "Coba Lagi",
            qualityStandard: "Kualitas Standar", qualityLow: "Kualitas Rendah",
            quiz: [
                { question: "APD yang wajib digunakan pada saat memasuki area tambang PT Indexim Coalindo adalah", answers: { a: "Sepatu safety, Helm safety, Kaca mata safety dan Baju reflector", b: "Sepatu safety, Helm safety, Masker dan Baju Reflector", c: "Sepatu safety, Helm safety, Sarung tangan dan baju reflector", d: "Kacamata safety, helm safety, sarung tangan dan baju reflector" }, correctAnswer: "a" }, { question: "Di bawah ini adalah jenis pekerjaan khusus yang ada di PT Indexim Coalindo kecuali:", answers: { a: "Pekerjaan di dekat sumber Panas dan Bahan Peledak", b: "Pekerjaan Pengangkatan dan penyanggan", c: "Pekerjaan di Ruang terbatas dan Pekerjaan di Air", d: "Pekerjaan di ketinggian dan Pekerjaan Listrik dan LOTO" }, correctAnswer: "b" }, { question: "Sebutkan chanel emergency dan no keadaan darurat PT Indexim Coalindo", answers: { a: "Radio chanel 10 Emergency dan Telp 0821-4886-4886", b: "Radio chanel 1 Emergency dan Telp 0822-4886-4886", c: "Radio chanel 10 Emergency dan Telp 0822-4886-4886", d: "Radio chanel 1 Emergency dan Telp 0821-4886-4886" }, correctAnswer: "d" }, { question: "Siapakah nama Kepala Teknik Tambang PT Indexim Coalindo?", answers: { a: "Hendrato Agung Gunawan", b: "Hendarto Agung Gunawirawan", c: "Hendrato Agung Gunawirawan", d: "Hendarto Agung Gunawan" }, correctAnswer: "a" }, { question: "Sebutkan golden rules PT Indexim Colindo yang ke 1:", answers: { a: "Pekerjaan listrik dan LOTO", b: "Pekerjaan di ketinggian", c: "Kendaraan dan Unit Bergerak", d: "Kegiatan Operasi dan Pengawasan" }, correctAnswer: "d" }, { question: "Siapa yang wajib menggunakan safety belt? jawaban yang paling tepat adalah", answers: { a: "Pengemudi dan Semua Petugas Safety", b: "Hanya Pengemudi saja", c: "Pengemudi dan Semua Pengawas", d: "Pengemudi dan Semua Penumpang" }, correctAnswer: "d" }, { question: "Berikut yang boleh melakukan pekerjaan di area PT INDEXIM adalah", answers: { a: "VISITOR", b: "Pekerja yang telah Mendapat ID CARD Mine Permit", c: "Pekerja baru yang belum dapat ID Mine Permit", d: "Semua Salah" }, correctAnswer: "b" }, { question: "KENDARAAN/UNIT BERGERAK & BEKERJA DI BENCH atau PENGGALIAN DINDING Merupakan Golden Rules ke ?", answers: { a: "3 dan 4", b: "6 dan 3", c: "4 dan 5", d: "5 dan 6" }, correctAnswer: "c" }, { question: "Berikut yang bukan isi dari Kebijakan Keselamatan Pertambangan PT INDEXIM COALINDO adalah", answers: { a: "Mematuhi peraturan perundang-undangan RI yang berlaku", b: "Meningkatkan pengetahuan dan kesadaran seluruh pekerja dan pengunjung PT IC tentang K3 dan KO", c: "Visi dan Misi Perusahaan", d: "Menggunakan obat-obatan terlarang di area kerja" }, correctAnswer: "d" }, { question: "Yang termasuk kewajiban Pekerja Tambang Kecuali?", answers: { a: "Pekerja tambang boleh menolak pekerjaan jika merasa bosan", b: "Melaksanakan pekerjaan sesuai dengan tata cara kerja yang aman", c: "Mematuhi Peraturan Keselamatan Kesehatan Kerja", d: "Pekerja tambang wajib menggunakan alat-alat pelindung diri dalam melaksanakan tugasnya" }, correctAnswer: "a" }
            ]
        },
        'en': {
            pageTitle: "Safety Induction - PT Indexim Coalindo", mainTitle: "PT INDEXIM COALINDO", mainSubtitle: "Complete the induction video to unlock the quiz.",
            popupStillWatchingTitle: "Are You Still Here?", popupStillWatchingBody: "Press the button to continue the video.", popupStillWatchingButton: "I Am Still Watching",
            quizTitle: "Safety Knowledge Quiz", quizSubtitle: "Please verify your data before starting the quiz.", submitQuizButton: "Submit Answers",
            welcomeMessage: "Welcome",
            regulationTitle: "Rules & Regulations Before Induction",
            regulationText: `<h4>1. Focus and Discipline</h4><ul><li>All participants are required to follow the induction process with full seriousness and attention.</li><li>During the video playback, participants are asked to focus on watching the entire video.</li></ul><h4>2. Video Playback Provisions</h4><ul><li>The induction video must be watched in its entirety from start to finish without exception.</li><li>Participants are allowed to use the pause feature only to allow time for taking notes or understanding important information.</li><li>Skip and fast forward features are not available to ensure all participants receive the material completely.</li></ul><h4>3. Note-Taking</h4><ul><li>Participants are encouraged to take notes on every important point presented in the video.</li><li>Special attention should be paid to technical aspects, operational procedures, and work safety symbols displayed.</li></ul><h4>4. Test and Understanding Evaluation</h4><ul><li>After all material has been presented, participants will be asked to take a short test or quiz.</li><li>This test serves as a means of evaluating the participant's level of understanding of the material.</li></ul><p>By proceeding, you agree to follow this safety induction session carefully. You are required to watch the entire video without skipping. The video's audio cannot be muted. After the video, you must answer all quiz questions correctly (100% score) to complete this induction. If you fail, you must retake the quiz until you succeed. Your completion data will be recorded by the system. Scroll down to agree.</p>`,
            agreeButton: "Agree & Continue",
            userDataTitle: "Participant Data", userName: "NAME", userNik: "NIK/NRP", userCompany: "COMPANY", userDepartment: "DEPARTMENT", userPosition: "POSITION", userEmail: "PERSONAL EMAIL", userDate: "SUBMISSION DATE",
            userDataError: "Permit data not found in the system.",
            successTitle: "Induction Complete!", successMessage: "Congratulations! You have successfully completed the quiz with a perfect score. You may now close this page.", closeButton: "Close",
            errorTitle: "Access Denied", errorMessage: "Please apply for a Mine Permit through your Department Admin first.",
            retryTitle: "Score Not Perfect",
            retryMessage: (score, total) => `You answered ${score} out of ${total} questions correctly. The correct answers have been locked. Please fix your answers and try again.`,
            retryButton: "Try Again",
            qualityStandard: "Standard Quality", qualityLow: "Low Quality",
            quiz: [
                { question: "What is the mandatory PPE when entering the PT Indexim Coalindo mine area?", answers: { a: "Safety shoes, Safety helmet, Safety glasses, and Reflector vest", b: "Safety shoes, Safety helmet, Mask, and Reflector vest", c: "Safety shoes, Safety helmet, Gloves, and Reflector vest", d: "Safety glasses, Safety helmet, Gloves, and Reflector vest" }, correctAnswer: "a" }, { question: "Below are special types of work at PT Indexim Coalindo, except:", answers: { a: "Work near Heat Sources and Explosives", b: "Lifting and supporting work", c: "Work in Confined Spaces and Work in Water", d: "Work at Height and Electrical Work and LOTO" }, correctAnswer: "b" }, { question: "What is the emergency channel and emergency number for PT Indexim Coalindo?", answers: { a: "Radio channel 10 Emergency and Phone 0821-4886-4886", b: "Radio channel 1 Emergency and Phone 0822-4886-4886", c: "Radio channel 10 Emergency and Phone 0822-4886-4886", d: "Radio channel 1 Emergency and Phone 0821-4886-4886" }, correctAnswer: "d" }, { question: "What is the name of the Mining Technical Head of PT Indexim Coalindo?", answers: { a: "Hendrato Agung Gunawan", b: "Hendarto Agung Gunawirawan", c: "Hendrato Agung Gunawirawan", d: "Hendarto Agung Gunawan" }, correctAnswer: "a" }, { question: "What is the 1st golden rule of PT Indexim Colindo?", answers: { a: "Electrical Work and LOTO", b: "Work at Height", c: "Vehicles and Mobile Units", d: "Operation and Supervision Activities" }, correctAnswer: "d" }, { question: "Who is required to use a safety belt? The most appropriate answer is", answers: { a: "The Driver and All Safety Officers", b: "Only the Driver", c: "The Driver and All Supervisors", d: "The Driver and All Passengers" }, correctAnswer: "d" }, { question: "Who is allowed to work in the PT INDEXIM area?", answers: { a: "VISITOR", b: "Workers who have received a Mine Permit ID CARD", c: "New workers who have not yet received a Mine Permit ID", d: "All are incorrect" }, correctAnswer: "b" }, { question: "VEHICLES/MOBILE UNITS & WORKING ON BENCH or WALL EXCAVATION are Golden Rules number?", answers: { a: "3 and 4", b: "6 and 3", c: "4 and 5", d: "5 and 6" }, correctAnswer: "c" }, { question: "Which is not part of the PT INDEXIM COALINDO Mining Safety Policy?", answers: { a: "Comply with the applicable laws and regulations of the Republic of Indonesia", b: "Increase the knowledge and awareness of all PT IC workers and visitors about K3 and KO", c: "Company Vision and Mission", d: "Using illegal drugs in the work area" }, correctAnswer: "d" }, { question: "Which of the following is not an obligation of a Mine Worker?", answers: { a: "A mine worker may refuse a job if they feel bored", b: "Perform work in accordance with safe work procedures", c: "Comply with Occupational Health and Safety Regulations", d: "A mine worker must use personal protective equipment when performing their duties" }, correctAnswer: "a" }
            ]
        }
    };

    let currentLanguage = 'in';
    let shuffledQuestions = [];
    let permitId = null;
    let progressSaveInterval = null;
    const allElements = {
        preloader: document.getElementById('preloader'), mainContainer: document.querySelector('.main-container'), whooshSound: document.getElementById('whoosh-sound'), video: document.getElementById('myVideo'), modal: document.getElementById('stayWatchingModal'), confirmButton: document.getElementById('confirmButton'), quizContainer: document.getElementById('quiz-container'), quizForm: document.getElementById('quiz-form'), submitQuizBtn: document.getElementById('submit-quiz-btn'), videoWrapper: document.getElementById('video-wrapper'), mainTitle: document.getElementById('main-title'), mainSubtitle: document.getElementById('main-subtitle'), progressBar: document.getElementById('progressBar'), langSwitcher: document.getElementById('lang-switcher'),
        errorScreen: document.getElementById('error-screen'),
        welcome: { name: document.getElementById('welcome-name'), nik: document.getElementById('welcome-nik'), posisi: document.getElementById('welcome-posisi'), perusahaan: document.getElementById('welcome-perusahaan') },
        regulation: { modal: document.getElementById('regulation-modal'), content: document.getElementById('rules-content'), agreeButton: document.getElementById('agree-button') },
        userInfo: { container: document.getElementById('user-info-details'), loader: document.getElementById('user-info-loader'), error: document.getElementById('user-info-error'), quizWrapper: document.getElementById('quiz-form-wrapper') },
        successScreen: { screen: document.getElementById('success-screen'), closeButton: document.getElementById('close-button') },
        retryModal: { modal: document.getElementById('retryModal'), message: document.getElementById('retryMessage'), button: document.getElementById('retry-button') }
    };

    const getPermitIdFromUrl = () => {
        const pathSegments = window.location.pathname.split('/').filter(segment => segment);
        const lastSegment = pathSegments.pop();
        if (lastSegment) { permitId = lastSegment; }
    };

    const showFatalError = (messageKey) => {
        allElements.preloader.style.display = 'none';
        const errorTitle = allElements.errorScreen.querySelector('h2');
        const errorMessage = allElements.errorScreen.querySelector('p');
        errorTitle.setAttribute('data-translate-key', 'errorTitle');
        errorMessage.setAttribute('data-translate-key', messageKey);
        changeLanguage(currentLanguage);
        allElements.errorScreen.classList.remove('hidden');
    };

    const fetchWelcomeData = async () => {
        if (!permitId) return false;
        try {
            const apiUrl = `/api/MinePermit/${permitId}`;
            const response = await fetch(apiUrl);
            if (!response.ok) return false;
            const data = await response.json();
            allElements.welcome.name.textContent = data.nama || 'Peserta';
            allElements.welcome.nik.textContent = `NIK: ${data.nik || '-'}`;
            allElements.welcome.posisi.textContent = data.posisi || '-';
            allElements.welcome.perusahaan.textContent = data.namaPerusahaan || '-';
            return true;
        } catch (error) {
            console.error("Gagal memuat data welcome:", error);
            return false;
        }
    };

    window.addEventListener('load', async () => {
        getPermitIdFromUrl();
        changeLanguage(currentLanguage);

        if (!permitId) {
            showFatalError('errorMessage');
            return;
        }

        const dataLoaded = await fetchWelcomeData();
        if (!dataLoaded) {
            showFatalError('userDataError');
            return;
        }

        setTimeout(() => {
            allElements.regulation.modal.style.visibility = 'visible';
            allElements.regulation.modal.style.opacity = '1';
        }, 4000);
    });

    const startInduction = () => {
        allElements.whooshSound.play().catch(e => console.error("Audio play failed:", e));
        allElements.preloader.style.opacity = '0';
        allElements.preloader.style.visibility = 'hidden';

        setTimeout(() => {
            allElements.langSwitcher.style.visibility = 'visible';
            allElements.langSwitcher.style.opacity = '1';
            allElements.mainContainer.style.visibility = 'visible';
            allElements.mainContainer.style.opacity = '1';
            setTimeout(() => {
                initializeVideoFeatures();
                allElements.video.play().catch(e => console.error("Video play failed:", e));
            }, 100);
        }, 800);
    };

    const initializeVideoFeatures = () => {
        const resumeTime = localStorage.getItem(`videoResumeTime_${permitId}`);
        if (resumeTime) {
            allElements.video.currentTime = parseFloat(resumeTime);
        }
        progressSaveInterval = setInterval(() => {
            localStorage.setItem(`videoResumeTime_${permitId}`, allElements.video.currentTime);
        }, 5000);

        const qualityButtons = document.querySelectorAll('.quality-button');
        qualityButtons.forEach(button => {
            button.addEventListener('click', function () {
                const currentTime = allElements.video.currentTime;
                const newSrc = this.dataset.src;

                qualityButtons.forEach(btn => btn.classList.remove('active'));
                this.classList.add('active');

                allElements.video.src = newSrc;
                allElements.video.addEventListener('loadeddata', () => {
                    allElements.video.currentTime = currentTime;
                    allElements.video.play();
                }, { once: true });
            });
        });
    };

    const changeLanguage = (lang) => {
        if (!translations[lang]) return;
        currentLanguage = lang;
        document.documentElement.lang = lang;
        const regulationTextEl = document.querySelector('[data-translate-key="regulationText"]');
        if (regulationTextEl) {
            regulationTextEl.parentElement.innerHTML = translations[lang].regulationText;
        }
        document.querySelectorAll('[data-translate-key]').forEach(el => {
            const key = el.dataset.translateKey;
            if (key !== 'regulationText' && translations[lang][key]) {
                el.textContent = translations[lang][key];
            }
        });
        document.title = translations[lang].pageTitle;
        allElements.langSwitcher.querySelectorAll('button').forEach(btn => {
            btn.classList.toggle('active', btn.dataset.lang === lang);
        });
        if (!allElements.quizContainer.classList.contains('hidden')) {
            buildQuiz();
        }
    };

    const buildUserDetails = (data) => {
        const detailsContainer = allElements.userInfo.container;
        detailsContainer.innerHTML = '';
        const date = data.tanggal ? new Date(data.tanggal) : null;
        let formattedDate = '-';
        if (date) {
            const options = { year: 'numeric', month: 'long', day: 'numeric' };
            formattedDate = date.toLocaleDateString(currentLanguage === 'in' ? 'id-ID' : 'en-US', options);
        }
        const items = [
            { key: 'userName', value: data.nama }, { key: 'userNik', value: data.nik },
            { key: 'userCompany', value: data.namaPerusahaan }, { key: 'userDepartment', value: data.departemen },
            { key: 'userPosition', value: data.posisi }, { key: 'userEmail', value: data.emailPribadi },
            { key: 'userDate', value: formattedDate }
        ];
        items.forEach(item => {
            const itemDiv = document.createElement('div');
            itemDiv.className = 'info-item';
            const labelDiv = document.createElement('div');
            labelDiv.className = 'info-item-label';
            labelDiv.setAttribute('data-translate-key', item.key);
            labelDiv.textContent = translations[currentLanguage][item.key];
            const valueSpan = document.createElement('span');
            valueSpan.className = 'info-item-value';
            valueSpan.textContent = item.value || '-';
            itemDiv.appendChild(labelDiv);
            itemDiv.appendChild(valueSpan);
            detailsContainer.appendChild(itemDiv);
        });
    };

    const fetchAndDisplayUserData = async () => {
        if (!permitId) { allElements.userInfo.error.classList.remove('hidden'); return; }
        allElements.userInfo.loader.classList.remove('hidden');
        allElements.userInfo.container.classList.add('hidden');
        allElements.userInfo.error.classList.add('hidden');
        allElements.userInfo.quizWrapper.classList.add('hidden');
        try {
            const apiUrl = `/api/MinePermit/${permitId}`;
            const response = await fetch(apiUrl);
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            const data = await response.json();
            buildUserDetails(data);
            allElements.userInfo.loader.classList.add('hidden');
            allElements.userInfo.container.classList.remove('hidden');
            allElements.userInfo.quizWrapper.classList.remove('hidden');
            buildQuiz();
        } catch (error) {
            console.error("Fetch error:", error);
            allElements.userInfo.loader.classList.add('hidden');
            allElements.userInfo.error.classList.remove('hidden');
        }
    };

    const uploadScore = async (score) => {
        if (!permitId) { console.error("Tidak bisa mengunggah skor, Permit ID tidak ada."); return; }
        const apiUrl = updateScoreUrl;
        const payload = { permitId: permitId, nilaiInduksi: score };
        try {
            const response = await fetch(apiUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', },
                body: JSON.stringify(payload)
            });
            if (!response.ok) throw new Error(`Gagal mengunggah skor. Status: ${response.status}`);
            const result = await response.json();
            console.log("Skor berhasil diunggah:", result);
        } catch (error) {
            console.error("Error saat mengunggah skor:", error);
        }
    };

    const calculateScore = () => {
        let score = 0;
        shuffledQuestions.forEach((currentQuestion, questionNumber) => {
            const selector = `input[name="question${questionNumber}"]:checked`;
            const userAnswerNode = allElements.quizForm.querySelector(selector);
            if (userAnswerNode && userAnswerNode.value === currentQuestion.correctAnswer) { score++; }
        });
        const totalQuestions = shuffledQuestions.length;
        const percentage = Math.round((score / totalQuestions) * 100);
        const langAlerts = translations[currentLanguage];

        if (percentage === 100) {
            uploadScore(100);
            allElements.quizContainer.classList.add('hidden');
            allElements.successScreen.screen.classList.remove('hidden');
            changeLanguage(currentLanguage);
        } else {
            shuffledQuestions.forEach((currentQuestion, questionNumber) => {
                const selector = `input[name="question${questionNumber}"]:checked`;
                const userAnswerNode = allElements.quizForm.querySelector(selector);
                const radios = allElements.quizForm.querySelectorAll(`input[name="question${questionNumber}"]`);

                if (userAnswerNode) {
                    const isCorrect = userAnswerNode.value === currentQuestion.correctAnswer;
                    const parentLabel = userAnswerNode.parentElement;
                    parentLabel.classList.remove('correct-answer', 'incorrect-answer');

                    if (isCorrect) {
                        parentLabel.classList.add('correct-answer');
                        radios.forEach(radio => radio.disabled = true);
                    } else {
                        parentLabel.classList.add('incorrect-answer');
                    }
                }
            });
            allElements.retryModal.message.textContent = langAlerts.retryMessage(score, totalQuestions);
            allElements.retryModal.modal.style.display = 'flex';
            setTimeout(() => allElements.retryModal.modal.style.opacity = '1', 10);
        }
    };

    const showQuiz = () => {
        const langQuiz = translations[currentLanguage];
        allElements.mainTitle.textContent = langQuiz.quizTitle;
        allElements.mainSubtitle.textContent = langQuiz.quizSubtitle;
        allElements.videoWrapper.classList.add('hidden');
        allElements.quizContainer.classList.remove('hidden');
        fetchAndDisplayUserData();
    };

    const buildQuiz = () => {
        const quizData = translations[currentLanguage].quiz;
        shuffledQuestions = [...quizData];
        shuffleArray(shuffledQuestions);
        allElements.quizForm.innerHTML = '';
        shuffledQuestions.forEach((currentQuestion, questionNumber) => {
            const questionCard = document.createElement('div');
            questionCard.className = 'question-card';
            const answerOptions = [];
            for (const letter in currentQuestion.answers) { answerOptions.push(`<label><input type="radio" name="question${questionNumber}" value="${letter}"><span>${currentQuestion.answers[letter]}</span></label>`); }
            questionCard.innerHTML = `<strong class="question-text">${questionNumber + 1}. ${currentQuestion.question}</strong><div class="answer-options">${answerOptions.join('')}</div>`;
            allElements.quizForm.appendChild(questionCard);
        });
    };

    function shuffleArray(array) { for (let i = array.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1));[array[i], array[j]] = [array[j], array[i]]; } }
    const showPopup = () => { if (allElements.video.paused) return; allElements.video.pause(); allElements.modal.style.display = 'flex'; setTimeout(() => { allElements.modal.style.opacity = '1'; allElements.modal.querySelector('.modal-content').style.transform = 'scale(1)'; }, 10); };
    const hidePopup = () => { allElements.modal.style.opacity = '0'; allElements.modal.querySelector('.modal-content').style.transform = 'scale(0.9)'; setTimeout(() => { allElements.modal.style.display = 'none'; allElements.video.play(); }, 300); };
    let popupInterval;
    const startPopupTimer = () => { clearInterval(popupInterval); popupInterval = setInterval(showPopup, 60000); };

    allElements.regulation.content.addEventListener('scroll', () => {
        const el = allElements.regulation.content;
        if (el.scrollHeight - el.scrollTop <= el.clientHeight + 1) {
            allElements.regulation.agreeButton.disabled = false;
        }
    });
    allElements.regulation.agreeButton.addEventListener('click', startInduction);
    allElements.langSwitcher.addEventListener('click', (e) => { if (e.target.tagName === 'BUTTON') { const lang = e.target.dataset.lang; changeLanguage(lang); } });
    allElements.video.addEventListener('ended', () => {
        clearInterval(popupInterval);
        localStorage.removeItem(`videoResumeTime_${permitId}`);
        showQuiz();
    });
    allElements.video.addEventListener('play', startPopupTimer);
    allElements.video.addEventListener('pause', () => { if (allElements.modal.style.display !== 'flex') clearInterval(popupInterval); });
    let maxPlaybackTime = 0;
    allElements.video.addEventListener('timeupdate', () => { if (allElements.video.currentTime > maxPlaybackTime + 1) allElements.video.currentTime = maxPlaybackTime; if (allElements.video.currentTime > maxPlaybackTime) maxPlaybackTime = allElements.video.currentTime; allElements.progressBar.style.width = `${(allElements.video.currentTime / allElements.video.duration) * 100}%`; });
    allElements.video.addEventListener('volumechange', () => { if (allElements.video.muted || allElements.video.volume < 1.0) { allElements.video.muted = false; allElements.video.volume = 1.0; } });
    document.addEventListener('visibilitychange', () => { if (document.hidden) allElements.video.pause(); else if (allElements.modal.style.display !== 'flex' && !allElements.video.ended) allElements.video.play(); });
    allElements.confirmButton.addEventListener('click', hidePopup);
    allElements.submitQuizBtn.addEventListener('click', calculateScore);
    allElements.successScreen.closeButton.addEventListener('click', () => window.close());
    allElements.retryModal.button.addEventListener('click', () => {
        allElements.retryModal.modal.style.opacity = '0';
        setTimeout(() => allElements.retryModal.modal.style.display = 'none', 300);
        allElements.quizForm.querySelectorAll('label.incorrect-answer').forEach(label => {
            label.classList.remove('incorrect-answer');
            const radio = label.querySelector('input[type="radio"]');
            if (radio) radio.checked = false;
        });
    });

    changeLanguage(currentLanguage);
});
