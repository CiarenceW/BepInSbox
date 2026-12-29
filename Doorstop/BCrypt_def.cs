#if WINDOWS
#pragma warning disable IDE1006 // Naming Styles

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal unsafe class BCrypt_def
{
    static nint Dll = 0;

    static delegate* unmanaged[Cdecl]<void> BCryptAddContextFunction = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptAddContextFunctionProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptCloseAlgorithmProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptConfigureContext = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptConfigureContextFunction = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptCreateContext = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptCreateHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptCreateMultiHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDecapsulate = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDecrypt = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDeleteContext = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDeriveKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDeriveKeyCapi = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDeriveKeyPBKDF2 = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDestroyHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDestroyKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDestroySecret = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDuplicateHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptDuplicateKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEncapsulate = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEncrypt = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumAlgorithms = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumContextFunctionProviders = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumContextFunctions = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumContexts = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumProviders = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptEnumRegisteredProviders = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptExportKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptFinalizeKeyPair = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptFinishHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptFreeBuffer = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptGenRandom = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptGenerateKeyPair = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptGenerateSymmetricKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptGetFipsAlgorithmMode = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptGetProperty = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptHashData = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptImportKey = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptImportKeyPair = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptKeyDerivation = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptOpenAlgorithmProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptProcessMultiOperations = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptQueryContextConfiguration = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptQueryContextFunctionConfiguration = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptQueryContextFunctionProperty = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptQueryProviderRegistration = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptRegisterConfigChangeNotify = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptRegisterProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptRemoveContextFunction = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptRemoveContextFunctionProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptResolveProviders = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptSecretAgreement = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptSetAuditingInterface = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptSetContextFunctionProperty = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptSetProperty = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptSignHash = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptUnregisterConfigChangeNotify = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptUnregisterProvider = (delegate* unmanaged[Cdecl]<void>)0;
	static delegate* unmanaged[Cdecl]<void> BCryptVerifySignature = (delegate* unmanaged[Cdecl]<void>)0;

	internal unsafe static void LoadOriginalLibrary(nint module)
	{
        Dll = module;

        BCryptAddContextFunction = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptAddContextFunction");
        BCryptAddContextFunctionProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptAddContextFunctionProvider");
        BCryptCloseAlgorithmProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptCloseAlgorithmProvider");
        BCryptConfigureContext = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptConfigureContext");
        BCryptConfigureContextFunction = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptConfigureContextFunction");
        BCryptCreateContext = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptCreateContext");
        BCryptCreateHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptCreateHash");
        BCryptCreateMultiHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptCreateMultiHash");
        BCryptDecapsulate = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDecapsulate");
        BCryptDecrypt = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDecrypt");
        BCryptDeleteContext = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDeleteContext");
        BCryptDeriveKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDeriveKey");
        BCryptDeriveKeyCapi = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDeriveKeyCapi");
        BCryptDeriveKeyPBKDF2 = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDeriveKeyPBKDF2");
        BCryptDestroyHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDestroyHash");
        BCryptDestroyKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDestroyKey");
        BCryptDestroySecret = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDestroySecret");
        BCryptDuplicateHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDuplicateHash");
        BCryptDuplicateKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptDuplicateKey");
        BCryptEncapsulate = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEncapsulate");
        BCryptEncrypt = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEncrypt");
        BCryptEnumAlgorithms = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumAlgorithms");
        BCryptEnumContextFunctionProviders = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumContextFunctionProviders");
        BCryptEnumContextFunctions = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumContextFunctions");
        BCryptEnumContexts = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumContexts");
        BCryptEnumProviders = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumProviders");
        BCryptEnumRegisteredProviders = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptEnumRegisteredProviders");
        BCryptExportKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptExportKey");
        BCryptFinalizeKeyPair = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptFinalizeKeyPair");
        BCryptFinishHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptFinishHash");
        BCryptFreeBuffer = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptFreeBuffer");
        BCryptGenRandom = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptGenRandom");
        BCryptGenerateKeyPair = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptGenerateKeyPair");
        BCryptGenerateSymmetricKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptGenerateSymmetricKey");
        BCryptGetFipsAlgorithmMode = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptGetFipsAlgorithmMode");
        BCryptGetProperty = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptGetProperty");
        BCryptHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptHash");
        BCryptHashData = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptHashData");
        BCryptImportKey = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptImportKey");
        BCryptImportKeyPair = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptImportKeyPair");
        BCryptKeyDerivation = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptKeyDerivation");
        BCryptOpenAlgorithmProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptOpenAlgorithmProvider");
        BCryptProcessMultiOperations = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptProcessMultiOperations");
        BCryptQueryContextConfiguration = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptQueryContextConfiguration");
        BCryptQueryContextFunctionConfiguration = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptQueryContextFunctionConfiguration");
        BCryptQueryContextFunctionProperty = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptQueryContextFunctionProperty");
        BCryptQueryProviderRegistration = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptQueryProviderRegistration");
        BCryptRegisterConfigChangeNotify = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptRegisterConfigChangeNotify");
        BCryptRegisterProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptRegisterProvider");
        BCryptRemoveContextFunction = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptRemoveContextFunction");
        BCryptRemoveContextFunctionProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptRemoveContextFunctionProvider");
        BCryptResolveProviders = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptResolveProviders");
        BCryptSecretAgreement = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptSecretAgreement");
        BCryptSetAuditingInterface = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptSetAuditingInterface");
        BCryptSetContextFunctionProperty = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptSetContextFunctionProperty");
        BCryptSetProperty = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptSetProperty");
        BCryptSignHash = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptSignHash");
        BCryptUnregisterConfigChangeNotify = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptUnregisterConfigChangeNotify");
        BCryptUnregisterProvider = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptUnregisterProvider");
        BCryptVerifySignature = (delegate* unmanaged[Cdecl]<void>)NativeLibrary.GetExport(Dll, "BCryptVerifySignature");
	}

	[UnmanagedCallersOnly(EntryPoint = "BCryptAddContextFunction")] 
	static void _BCryptAddContextFunction() { BCryptAddContextFunction(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptAddContextFunctionProvider")] 
	static void _BCryptAddContextFunctionProvider() { BCryptAddContextFunctionProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptCloseAlgorithmProvider")] 
	static void _BCryptCloseAlgorithmProvider() { BCryptCloseAlgorithmProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptConfigureContext")] 
	static void _BCryptConfigureContext() { BCryptConfigureContext(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptConfigureContextFunction")] 
	static void _BCryptConfigureContextFunction() { BCryptConfigureContextFunction(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptCreateContext")] 
	static void _BCryptCreateContext() { BCryptCreateContext(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptCreateHash")] 
	static void _BCryptCreateHash() { BCryptCreateHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptCreateMultiHash")] 
	static void _BCryptCreateMultiHash() { BCryptCreateMultiHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDecapsulate")] 
	static void _BCryptDecapsulate() { BCryptDecapsulate(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDecrypt")] 
	static void _BCryptDecrypt() { BCryptDecrypt(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDeleteContext")] 
	static void _BCryptDeleteContext() { BCryptDeleteContext(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDeriveKey")] 
	static void _BCryptDeriveKey() { BCryptDeriveKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDeriveKeyCapi")] 
	static void _BCryptDeriveKeyCapi() { BCryptDeriveKeyCapi(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDeriveKeyPBKDF2")] 
	static void _BCryptDeriveKeyPBKDF2() { BCryptDeriveKeyPBKDF2(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDestroyHash")] 
	static void _BCryptDestroyHash() { BCryptDestroyHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDestroyKey")] 
	static void _BCryptDestroyKey() { BCryptDestroyKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDestroySecret")] 
	static void _BCryptDestroySecret() { BCryptDestroySecret(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDuplicateHash")] 
	static void _BCryptDuplicateHash() { BCryptDuplicateHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptDuplicateKey")] 
	static void _BCryptDuplicateKey() { BCryptDuplicateKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEncapsulate")] 
	static void _BCryptEncapsulate() { BCryptEncapsulate(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEncrypt")] 
	static void _BCryptEncrypt() { BCryptEncrypt(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumAlgorithms")] 
	static void _BCryptEnumAlgorithms() { BCryptEnumAlgorithms(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumContextFunctionProviders")] 
	static void _BCryptEnumContextFunctionProviders() { BCryptEnumContextFunctionProviders(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumContextFunctions")] 
	static void _BCryptEnumContextFunctions() { BCryptEnumContextFunctions(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumContexts")] 
	static void _BCryptEnumContexts() { BCryptEnumContexts(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumProviders")] 
	static void _BCryptEnumProviders() { BCryptEnumProviders(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptEnumRegisteredProviders")] 
	static void _BCryptEnumRegisteredProviders() { BCryptEnumRegisteredProviders(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptExportKey")] 
	static void _BCryptExportKey() { BCryptExportKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptFinalizeKeyPair")] 
	static void _BCryptFinalizeKeyPair() { BCryptFinalizeKeyPair(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptFinishHash")] 
	static void _BCryptFinishHash() { BCryptFinishHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptFreeBuffer")] 
	static void _BCryptFreeBuffer() { BCryptFreeBuffer(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptGenRandom")] 
	static void _BCryptGenRandom() { BCryptGenRandom(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptGenerateKeyPair")] 
	static void _BCryptGenerateKeyPair() { BCryptGenerateKeyPair(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptGenerateSymmetricKey")] 
	static void _BCryptGenerateSymmetricKey() { BCryptGenerateSymmetricKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptGetFipsAlgorithmMode")] 
	static void _BCryptGetFipsAlgorithmMode() { BCryptGetFipsAlgorithmMode(); } 
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptGetProperty")] 
	static void _BCryptGetProperty() { BCryptGetProperty(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptHash")] 
	static void _BCryptHash() { BCryptHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptHashData")] 
	static void _BCryptHashData() { BCryptHashData(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptImportKey")] 
	static void _BCryptImportKey() { BCryptImportKey(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptImportKeyPair")] 
	static void _BCryptImportKeyPair() { BCryptImportKeyPair(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptKeyDerivation")] 
	static void _BCryptKeyDerivation() { BCryptKeyDerivation(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptOpenAlgorithmProvider")] 
	static void _BCryptOpenAlgorithmProvider() { BCryptOpenAlgorithmProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptProcessMultiOperations")] 
	static void _BCryptProcessMultiOperations() { BCryptProcessMultiOperations(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptQueryContextConfiguration")] 
	static void _BCryptQueryContextConfiguration() { BCryptQueryContextConfiguration(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptQueryContextFunctionConfiguration")] 
	static void _BCryptQueryContextFunctionConfiguration() { BCryptQueryContextFunctionConfiguration(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptQueryContextFunctionProperty")] 
	static void _BCryptQueryContextFunctionProperty() { BCryptQueryContextFunctionProperty(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptQueryProviderRegistration")] 
	static void _BCryptQueryProviderRegistration() { BCryptQueryProviderRegistration(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptRegisterConfigChangeNotify")] 
	static void _BCryptRegisterConfigChangeNotify() { BCryptRegisterConfigChangeNotify(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptRegisterProvider")] 
	static void _BCryptRegisterProvider() { BCryptRegisterProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptRemoveContextFunction")] 
	static void _BCryptRemoveContextFunction() { BCryptRemoveContextFunction(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptRemoveContextFunctionProvider")] 
	static void _BCryptRemoveContextFunctionProvider() { BCryptRemoveContextFunctionProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptResolveProviders")] 
	static void _BCryptResolveProviders() { BCryptResolveProviders(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptSecretAgreement")] 
	static void _BCryptSecretAgreement() { BCryptSecretAgreement(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptSetAuditingInterface")] 
	static void _BCryptSetAuditingInterface() { BCryptSetAuditingInterface(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptSetContextFunctionProperty")] 
	static void _BCryptSetContextFunctionProperty() { BCryptSetContextFunctionProperty(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptSetProperty")] 
	static void _BCryptSetProperty() { BCryptSetProperty(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptSignHash")] 
	static void _BCryptSignHash() { BCryptSignHash(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptUnregisterConfigChangeNotify")] 
	static void _BCryptUnregisterConfigChangeNotify() { BCryptUnregisterConfigChangeNotify(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptUnregisterProvider")] 
	static void _BCryptUnregisterProvider() { BCryptUnregisterProvider(); }
	
	[UnmanagedCallersOnly(EntryPoint = "BCryptVerifySignature")] 
	static void _BCryptVerifySignature() { BCryptVerifySignature(); }
}
#pragma warning restore IDE1006 // Naming Styles
#endif