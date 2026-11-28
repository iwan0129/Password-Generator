const advancedOptionsStorageKey = "password-generator.advanced-options-open";

window.passwordGeneratorPreferences = {
    getAdvancedOptionsOpen: () => localStorage.getItem(advancedOptionsStorageKey) === "true",
    setAdvancedOptionsOpen: isOpen => localStorage.setItem(advancedOptionsStorageKey, String(isOpen))
};
