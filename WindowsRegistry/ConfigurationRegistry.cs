using System;
using System.Diagnostics;
using Microsoft.Win32;

namespace VSClearType {
	/// <summary>
	/// Schreiben und Lesen von Windows Registry-Einträgen.
	/// </summary>
	internal sealed class ConfigurationRegistry {
		/// <summary>
		/// Ablageort für Einstellungen dieser Visual Studio-Extension.
		/// </summary>
		private const string RegistryKey = "Software\\VSExtensions\\ClearType";

		/// <summary>
		/// Registry-Schlüssel für TextHintingMode.
		/// </summary>
		private const string HintingKey = "TextHintingMode";

		/// <summary>
		/// Registry-Schlüssel für TextFormattingMode.
		/// </summary>
		private const string FormattingKey = "TextFormattingMode";

		/// <summary>
		/// Registry-Schlüssel für TextRenderingMode.
		/// </summary>
		private const string RenderingKey = "TextRenderingMode";

		/// <summary>
		/// ClearType-Konfigurationseinstellungen.
		/// </summary>
		public ConfigurationSettings Settings { get; }

		/// <summary>
		/// Initialisierung der ClearType-Konfigurationseinstellungen.
		/// </summary>
		public ConfigurationRegistry() {
			Settings = new ConfigurationSettings();
			Load();
		}

		/// <summary>
		/// Liest alle ClearType-Einstellungen aus der Windows Registry in diese Configuration Settings.
		/// </summary>
		public void Load() {
			using (var registry = Registry.CurrentUser.OpenSubKey(RegistryKey)) {
				if (registry == null) {
					// Wiederherstellung der Standardwerte, wenn keine Registry-Einträge vorhanden sind.
					Settings.Options.Hinting = DefaultOptions.Hinting;
					Settings.Options.Formatting = DefaultOptions.Formatting;
					Settings.Options.Rendering = DefaultOptions.Rendering;
				} else {
					// Übernahme der Registry-Einträge in die ClearType-Konfigurationseinstellungen.
					Settings.Options.Hinting = registry.GetEnum(HintingKey, DefaultOptions.Hinting);
					Settings.Options.Formatting = registry.GetEnum(FormattingKey, DefaultOptions.Formatting);
					Settings.Options.Rendering = registry.GetEnum(RenderingKey, DefaultOptions.Rendering);
				}
			}
		}

		/// <summary>
		/// Schreibt alle ClearType-Konfigurationseinstellungen in die Windows Registry.
		/// </summary>
		public void Save() {
			try {
				using (var subKey = Registry.CurrentUser.CreateSubKey(RegistryKey)) {
					subKey.SetValue(HintingKey, Settings.Options.Hinting.ToString());
					subKey.SetValue(FormattingKey, Settings.Options.Formatting.ToString());
					subKey.SetValue(RenderingKey, Settings.Options.Rendering.ToString());
				}
			} catch (Exception exception) {
				Debug.WriteLine($"ClearType settings could not be saved: {exception}");
			}
		}
	}
}
