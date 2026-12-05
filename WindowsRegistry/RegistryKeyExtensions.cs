using System;

using Microsoft.Win32;

namespace VSClearType {
	/// <summary>
	/// Typbasierte nullable Konvertierungen von Subkeys.
	/// </summary>
	internal static class RegistryKeyExtensions {
		/// <summary>
		/// Konvertierung des Subkeys in Enum-Wert
		/// </summary>
		/// <typeparam name="S">Typ des Enums.</typeparam>
		/// <param name="registry">RegistryKey.</param>
		/// <param name="key">Schlüssel des Subkeys.</param>
		/// <param name="defaultValue">Standardwert, falls Schlüssel nicht existiert.</param>
		/// <returns>Wert des Subkeys oder Standardwert, falls Schlüssel nicht existiert.</returns>
		public static T GetEnum<T>(this RegistryKey registry, string key, T defaultValue) where T : struct, Enum {
			if (registry.GetValue(key) is not string subKey || !Enum.TryParse(subKey, out T enumValue)) {
				return defaultValue;
			}

			return Enum.IsDefined(typeof(T), enumValue) ? enumValue : defaultValue;
		}

		/// <summary>
		/// Konvertierung des Subkeys in booleschen Wert.
		/// </summary>
		/// <param name="registry">RegistryKey.</param>
		/// <param name="key">Schlüssel des Subkeys.</param>
		/// <param name="defaultValue">Standardwert, falls Schlüssel nicht existiert.</param>
		/// <returns>Wert des Subkeys oder Standardwert, falls Schlüssel nicht existiert.</returns>
		public static bool GetBool(this RegistryKey registry, string key, bool defaultValue) {
			var value = registry.GetValue(key);

			switch (value) {
				case bool boolValue:
					return boolValue;
				case int intValue:
					return intValue != 0;
				default:
					return value is string stringValue && bool.TryParse(stringValue, out var parsedValue)
					? parsedValue
					: defaultValue;
			}
		}
	}
}
