# Secure Data App Context

## Project identity

This repository defines a Windows desktop application for securely managing sensitive data stored on an external drive. The project is an offline-first WPF application built with C# on .NET 8, following Clean MVVM, using SQLite for metadata, and using password-based key derivation plus AES-256 encryption for protected content.

This repository is still documentation-first. There is no application source code yet. The current project context comes from:

- `documents/Desktop_App_Architecture_Summary.docx`
- `documents/drive encryption strategy research.docx`
- `documents/Architecture Pattern Clean MVVM.md`
- `documents/Project Structure Recommendation.md`
- `documents/Update Server Structure.md`

## What the app is intended to do

The app is meant to:

- authenticate users locally
- enforce role-based access control for Admin, Editor, and Viewer roles
- initialize a removable drive as an application-controlled secure vault
- encrypt uploaded files before they are stored on the drive
- manage logical directories and file metadata
- decrypt files only when needed for viewing or downloading
- support English and Arabic UI with LTR and RTL switching
- open supported files in their default external applications
- eventually support app updates, drive migration, and audit logging

Supported data includes office documents, PDFs, images, and GIS-related files such as rasters, vectors, and models.

## Recommended stack

- UI: WPF
- Runtime: .NET 8
- Language: C#
- Pattern: Clean MVVM
- Metadata storage: SQLite
- ORM: Entity Framework Core
- File access: `System.IO`
- Password hashing: BCrypt
- Data encryption: PBKDF2-derived keys plus AES-256

This stack remains a strong fit for a Windows-only desktop application that needs native filesystem access, removable-drive management, localization, and strong local cryptography support.

## Intended architecture

The target architecture across the documents is:

1. Presentation layer
2. ViewModels
3. Application or business services
4. Data access layer
5. Domain layer

Core services expected by the design:

- authentication service
- authorization or RBAC service
- encryption service
- file service or file manager
- drive manager

Suggested logical flow:

`WPF UI -> ViewModels -> Services -> SQLite + external drive`

## Secure drive model

The updated documents now define the drive strategy much more clearly. The external drive is not just storage; it becomes an application-controlled secure vault.

Initialization flow:

1. Detect and validate the connected drive
2. Create a hidden vault structure
3. Initialize the vault database
4. Generate a random 256-bit master key
5. Protect that master key with a password-derived key
6. Store vault configuration on the drive

Expected vault structure:

```text
/AppVault/
  /data/       encrypted files
  /meta/       metadata-related support content
  vault.db     source-of-truth SQLite database on the drive
  config.json  encrypted key material and crypto settings
```

The app "locks" the drive logically rather than physically. The operating system can still see the drive, but the files should be unreadable outside the app because stored content is encrypted and file names are randomized.

## Security model

The security design is now much more concrete.

Authentication:

- username and password
- passwords stored as BCrypt hashes

Authorization:

- RBAC enforced in the application
- roles currently defined as Admin, Editor, and Viewer

Data protection:

- generate a random 256-bit master key during drive initialization
- derive a key from the user password using PBKDF2
- use the derived key to encrypt the master key
- store the encrypted master key, salt, and iteration settings in `config.json`
- use the decrypted master key at runtime to encrypt and decrypt files with AES-256

Session handling:

- no JWT requirement
- use an in-process authenticated session model
- keep the session in memory only
- auto-logout after inactivity
- require re-authentication after restart or drive reconnection

Drive access control:

- no drive-level encryption
- no expectation of physical OS-level blocking
- protection comes from encrypted file content, encrypted key storage, randomized file names, hidden vault structure, and app-enforced authorization

## Metadata split

One of the biggest earlier ambiguities is now resolved. Metadata is intentionally split between machine-local convenience data and drive-portable source-of-truth data.

Machine-local SQLite may contain:

- UI preferences
- language and RTL/LTR settings
- recently opened files
- cached thumbnails or previews
- session references
- temp decrypted file references

This local data is considered rebuildable and non-critical.

The drive must carry the true source of truth in `vault.db`, including:

- users
- roles and permissions
- file metadata
- audit logs
- encryption metadata

The design explicitly says the following must not live only on the PC:

- encryption keys
- file ownership truth
- RBAC truth
- real-to-encrypted file mapping

This makes the drive portable across machines and avoids dependence on the original PC.

## Key storage and recovery

The project now has a clear key-management direction:

- raw master key is never stored directly
- encrypted master key is stored on the drive
- salt is stored on the drive
- derived key exists only at runtime
- password is never stored

Recovery design:

- generate an admin recovery key during initialization
- use the recovery key to recover access to the encrypted master key if needed
- store that recovery key outside the normal runtime path, such as printed custody or a secure central system

This means a lost or reinstalled PC should not block access as long as the drive and correct credentials are available.

## File storage and access behavior

The intended file lifecycle is:

- upload file
- encrypt file
- store encrypted bytes in `/AppVault/data`
- store metadata in `vault.db`
- use randomized stored names instead of original names

The intended read flow is:

- authenticate user
- check RBAC
- load metadata
- decrypt file in memory or controlled temporary storage
- open the file in the relevant external application

For large GIS content, the documents explicitly recommend stream encryption instead of loading very large files fully into memory.

## Localization direction

The localization requirements remain strong and project-specific:

- English and Arabic
- runtime language switching
- runtime layout-direction switching
- RTL-aware alignment and navigation
- `.resx` resources
- Unicode-capable fonts

Stored files do not change when the language changes; only the application UI changes.

## Update strategy

The app is still best described as offline-first rather than offline-only. The updated documents keep an online update mechanism for software delivery while the vault itself remains usable without internet.

Current update direction:

- host installers and delta packages under an `/updates/` structure
- keep a `latest.json` manifest
- check for updates through an HTTP endpoint when available
- restart after applying an update
- keep drive-format versioning so the app can offer migration when a newer app opens an older vault

Squirrel.Windows is currently the named update approach in the documentation.

## Evaluation summary

### What is now well-defined

- BCrypt is the chosen password hashing approach
- PBKDF2 plus AES-256 is the chosen data-encryption model
- JWT has been replaced by an in-memory authenticated session
- metadata responsibilities are split between PC-local cache data and drive-portable source-of-truth data
- key storage and recovery now have a concrete direction
- logical drive locking is explained realistically
- the secure vault folder structure is now explicit

### Remaining implementation questions

- define the exact `vault.db` schema and table relationships
- define whether temp decrypted files can be fully memory-only for some formats
- define the inactivity timeout value and session-expiry behavior precisely
- define the exact recovery-key issuance and rotation process
- define how file viewers are launched safely for decrypted output
- decide whether audit logging ships in MVP or immediately after MVP
- decide whether local-machine SQLite is a separate database or a cache inside the same app data store

## Current repository reality

The repository still contains planning material only. There are no source folders, solution files, tests, or deployment scripts yet. This `context.md` is therefore implementation guidance derived from the latest project documents, not a description of an existing codebase.

## Practical implementation baseline

If development starts from this repo, the first concrete milestone should likely include:

- WPF shell application
- MVVM project structure
- vault initialization workflow
- `vault.db` setup and seed data
- BCrypt-based local authentication
- in-memory session service
- RBAC model and service enforcement
- encrypted file upload and retrieval flow
- English and Arabic resources
- external drive disconnect handling

## Project status

Status: architecture and security direction are now substantially clearer, but implementation has not yet started in this repository.

Confidence level: medium-high. The core design is now coherent enough to begin implementation, with the remaining open points mainly at the level of schema, runtime behavior, and operational details.
