
document.addEventListener("DOMContentLoaded", function () {

    // =================================
    // SIDEBAR COLLAPSE AND FLOATING BUTTON
    // =================================

    const page = document.getElementById("dashboardPage");
    const sidebarToggle = document.getElementById("sidebarToggle");
    const floatingToggle = document.getElementById("floatingSidebarToggle");

    sidebarToggle.addEventListener("click", function () {
        page.classList.add("sidebar-collapsed");
    });

    let dragging = false;
    let moved = false;
    let startX = 0;
    let startY = 0;
    let initialLeft = 0;
    let initialTop = 0;

    floatingToggle.addEventListener("pointerdown", function (event) {
        dragging = true;
        moved = false;
        startX = event.clientX;
        startY = event.clientY;

        const rect = floatingToggle.getBoundingClientRect();
        initialLeft = rect.left;
        initialTop = rect.top;

        floatingToggle.setPointerCapture(event.pointerId);
    });

    floatingToggle.addEventListener("pointermove", function (event) {
        if (!dragging) return;

        const deltaX = event.clientX - startX;
        const deltaY = event.clientY - startY;

        if (Math.abs(deltaX) > 4 || Math.abs(deltaY) > 4) {
            moved = true;
        }

        if (moved) {
            const maxLeft = window.innerWidth - floatingToggle.offsetWidth;
            const maxTop = window.innerHeight - floatingToggle.offsetHeight;

            floatingToggle.style.left =
                Math.max(0, Math.min(maxLeft, initialLeft + deltaX)) + "px";

            floatingToggle.style.top =
                Math.max(0, Math.min(maxTop, initialTop + deltaY)) + "px";
        }
    });

    floatingToggle.addEventListener("pointerup", function () {
        dragging = false;
    });

    floatingToggle.addEventListener("pointercancel", function () {
        dragging = false;
    });

    floatingToggle.addEventListener("click", function (event) {
        if (moved) {
            event.preventDefault();
            moved = false;
            return;
        }

        page.classList.remove("sidebar-collapsed");
    });

    window.addEventListener("resize", function () {
        if (!page.classList.contains("sidebar-collapsed")) return;

        const rect = floatingToggle.getBoundingClientRect();

        floatingToggle.style.left =
            Math.max(0, Math.min(window.innerWidth - rect.width, rect.left)) + "px";

        floatingToggle.style.top =
            Math.max(0, Math.min(window.innerHeight - rect.height, rect.top)) + "px";
    });



    // =================================
    // SIDEBAR DROPDOWN MENUS
    // =================================

    const sidebarMenus = [
        {
            toggle: document.getElementById("addMenuToggle"),
            menu: document.getElementById("addMenu")
        },
        {
            toggle: document.getElementById("viewMenuToggle"),
            menu: document.getElementById("viewMenu")
        },
        {
            toggle: document.getElementById("editMenuToggle"),
            menu: document.getElementById("editMenu")
        }
    ];

    // Open one menu at a time
    sidebarMenus.forEach(function (item) {

        item.toggle.addEventListener("click", function (event) {
            event.stopPropagation();

            const wasOpen = item.menu.classList.contains("open");

            // Close all menus first
            sidebarMenus.forEach(function (other) {
                other.menu.classList.remove("open");
            });

            // Open the selected menu if it was previously closed
            if (!wasOpen) {
                item.menu.classList.add("open");
            }
        });

    });

    // =================================
    // TIMER
    // =================================

    const timerTime = document.getElementById("timerModeToggle");
    const timerLabel = document.getElementById("timerLabel");
    const timerModeMenu = document.getElementById("timerModeMenu");

    const timerStart = document.getElementById("timerStart");
    const timerPause = document.getElementById("timerPause");

    const shortBreakDisplay = document.getElementById("shortBreakDisplay");
    const longBreakDisplay = document.getElementById("longBreakDisplay");

    const timerModes = {
        work: { name: "Work Time", duration: 60 * 60 },
        short: { name: "Short Break", duration: 15 * 60 },
        long: { name: "Long Break", duration: 30 * 60 }
    };

    let activeMode = "work";
    let remainingSeconds = timerModes.work.duration;
    let timerInterval = null;

    function formatTime(seconds) {
        const hours = Math.floor(seconds / 3600);
        const minutes = Math.floor((seconds % 3600) / 60);
        const secs = seconds % 60;

        return [
            hours,
            minutes.toString().padStart(2, "0"),
            secs.toString().padStart(2, "0")
        ].join(":");
    }

    function updateTimerDisplay() {
        timerTime.textContent = formatTime(remainingSeconds);
        timerLabel.textContent = timerModes[activeMode].name;

        shortBreakDisplay.textContent =
            formatTime(timerModes.short.duration).replace(/^00:/, "");

        longBreakDisplay.textContent =
            formatTime(timerModes.long.duration).replace(/^00:/, "");
    }

    function pauseTimer() {
        if (timerInterval !== null) {
            clearInterval(timerInterval);
            timerInterval = null;
        }
    }

    function startTimer() {
        if (timerInterval !== null || remainingSeconds <= 0) return;

        timerInterval = setInterval(function () {
            remainingSeconds--;
            updateTimerDisplay();

            if (remainingSeconds <= 0) {
                pauseTimer();
                alert(timerModes[activeMode].name + " finished!");
            }
        }, 1000);
    }

    function changeTimer(mode) {
        if (!timerModes[mode]) return;

        pauseTimer();
        activeMode = mode;
        remainingSeconds = timerModes[mode].duration;

        updateTimerDisplay();
        timerModeMenu.classList.remove("open", "open-up");
    }

    function positionTimerMenu() {
        timerModeMenu.classList.remove("open-up");
        timerModeMenu.classList.add("open");

        requestAnimationFrame(function () {
            const menuRect = timerModeMenu.getBoundingClientRect();
            const spaceBelow = window.innerHeight - menuRect.bottom;

            if (spaceBelow < 12) {
                timerModeMenu.classList.add("open-up");
            }
        });
    }

    timerTime.addEventListener("click", function (event) {
        event.stopPropagation();

        if (timerModeMenu.classList.contains("open")) {
            timerModeMenu.classList.remove("open", "open-up");
        } else {
            positionTimerMenu();
        }
    });

    timerModeMenu.querySelectorAll("[data-mode]").forEach(function (button) {
        button.addEventListener("click", function () {
            changeTimer(button.dataset.mode);
        });
    });

    timerStart.addEventListener("click", startTimer);
    timerPause.addEventListener("click", pauseTimer);


    // =================================
    // TIMER SETTINGS AND DATABASE PRESETS
    // =================================

    const settingsModal = document.getElementById("timerSettingsModal");
    const settingsOpen = document.getElementById("timerSettingsOpen");
    const settingsClose = document.getElementById("timerSettingsClose");
    const settingsCancel = document.getElementById("timerSettingsCancel");
    const settingsSave = document.getElementById("timerSettingsSave");

    const presetSelect = document.getElementById("timerPresetSelect");
    const applyPresetButton = document.getElementById("applyTimerPreset");
    const presetNameInput = document.getElementById("timerPresetName");

    const workInput = document.getElementById("workDuration");
    const shortInput = document.getElementById("shortDuration");
    const longInput = document.getElementById("longDuration");

    const tokenInput = settingsModal.querySelector(
        'input[name="__RequestVerificationToken"]'
    );

    let savedPresets = [];

    function fillPresetFields(preset) {
        workInput.value = preset.workDurationMinutes;
        shortInput.value = preset.shortBreakMinutes;
        longInput.value = preset.longBreakMinutes;
    }

    // Load saved presets from the database
    async function loadPresets() {
        console.log("Loading timer presets...");

        const response = await fetch("/TimerSettings/GetPresets");

        console.log("Preset response status:", response.status);

        if (!response.ok) {
            throw new Error("Could not retrieve saved timer presets.");
        }

        savedPresets = await response.json();

        presetSelect.innerHTML =
            '<option value="">Choose a preset...</option>';

        savedPresets.forEach(function (preset) {
            const option = document.createElement("option");

            option.value = preset.timerSettingID;
            option.textContent = preset.name;

            presetSelect.appendChild(option);
        });

        console.log("Presets loaded:", savedPresets);
    }

    // Apply selected timer durations
    function applyDurations(work, short, long) {
        timerModes.work.duration = work * 60;
        timerModes.short.duration = short * 60;
        timerModes.long.duration = long * 60;

        pauseTimer();

        remainingSeconds = timerModes[activeMode].duration;

        updateTimerDisplay();
    }

    // Open timer settings and retrieve saved presets
    async function openSettings() {
        console.log("Timer settings opened.");

        settingsModal.classList.add("open");
        settingsModal.setAttribute("aria-hidden", "false");

        presetNameInput.value = "";
        presetSelect.value = "";

        workInput.value = timerModes.work.duration / 60;
        shortInput.value = timerModes.short.duration / 60;
        longInput.value = timerModes.long.duration / 60;

        try {
            await loadPresets();
        } catch (error) {
            console.error("Error loading timer presets:", error);
            alert(error.message);
        }

        presetNameInput.focus();
    }

    // Close timer settings
    function closeSettings() {
        settingsModal.classList.remove("open");
        settingsModal.setAttribute("aria-hidden", "true");
    }

    // Open and close modal buttons
    settingsOpen.addEventListener("click", openSettings);
    settingsClose.addEventListener("click", closeSettings);
    settingsCancel.addEventListener("click", closeSettings);

    // Populate duration fields when a preset is selected
    presetSelect.addEventListener("change", function () {
        const selectedPreset = savedPresets.find(function (preset) {
            return preset.timerSettingID === Number(presetSelect.value);
        });

        if (selectedPreset) {
            fillPresetFields(selectedPreset);
            presetNameInput.value = "";
        }
    });

    // Apply selected preset to the timer
    applyPresetButton.addEventListener("click", function () {
        const selectedPreset = savedPresets.find(function (preset) {
            return preset.timerSettingID === Number(presetSelect.value);
        });

        if (!selectedPreset) {
            alert("Please select a saved timer preset first.");
            return;
        }

        applyDurations(
            selectedPreset.workDurationMinutes,
            selectedPreset.shortBreakMinutes,
            selectedPreset.longBreakMinutes
        );

        closeSettings();
    });

    // Save a new custom preset to the database
    settingsSave.addEventListener("click", async function () {
        const name = presetNameInput.value.trim();
        const work = Number(workInput.value);
        const short = Number(shortInput.value);
        const long = Number(longInput.value);

        if (!name) {
            alert("Please enter a name for your custom preset.");
            presetNameInput.focus();
            return;
        }

        if (
            !Number.isInteger(work) || work < 1 || work > 180 ||
            !Number.isInteger(short) || short < 1 || short > 60 ||
            !Number.isInteger(long) || long < 1 || long > 120
        ) {
            alert("Please enter valid timer durations.");
            return;
        }

        if (!tokenInput) {
            alert("The security token is missing. Please refresh the page and try again.");
            return;
        }

        settingsSave.disabled = true;

        try {
            const response = await fetch("/TimerSettings/SavePreset", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": tokenInput.value
                },
                body: JSON.stringify({
                    name: name,
                    workDurationMinutes: work,
                    shortBreakMinutes: short,
                    longBreakMinutes: long,
                    isPreset: false
                })
            });

            const result = await response.json();

            if (!response.ok) {
                throw new Error(result.message || "Could not save the preset.");
            }

            await loadPresets();

            presetSelect.value = result.timerSettingID;

            applyDurations(work, short, long);
            closeSettings();

            alert("Your custom timer preset was saved.");

        } catch (error) {
            console.error("Error saving timer preset:", error);
            alert(error.message);

        } finally {
            settingsSave.disabled = false;
        }
    });

    // Close modal when clicking outside its content
    settingsModal.addEventListener("click", function (event) {
        if (event.target === settingsModal) {
            closeSettings();
        }
    });


    // =================================
    // CLOSE MENUS WITH ESCAPE / OUTSIDE CLICK
    // =================================

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            closeSettings();
            timerModeMenu.classList.remove("open", "open-up");
            sidebarMenus.forEach(function (item) {
                item.menu.classList.remove("open");
            });
        }
    });

    document.addEventListener("click", function (event) {

        if (!event.target.closest(".quick-menu-container")) {
            sidebarMenus.forEach(function (item) {
                item.menu.classList.remove("open");
            });
        }

        if (!event.target.closest(".timer-display")) {
            timerModeMenu.classList.remove("open", "open-up");
        }

    });


    // =================================
    // INITIALIZE TIMER DISPLAY
    // =================================

    updateTimerDisplay();

});