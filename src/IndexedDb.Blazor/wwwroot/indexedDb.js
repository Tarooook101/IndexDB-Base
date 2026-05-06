// ═══════════════════════════════════════════════════════════════════════════
// IndexedDb.Blazor — JavaScript Module
// Provides a complete IndexedDB abstraction consumed by the C# interop layer.
// This is an ES module loaded via JS Isolation.
// ═══════════════════════════════════════════════════════════════════════════

/**
 * Map of open database connections keyed by database name.
 * @type {Map<string, IDBDatabase>}
 */
const databases = new Map();

// ─── Database Lifecycle ──────────────────────────────────────────────────

/**
 * Opens (or creates/upgrades) an IndexedDB database with the given schema.
 * @param {string} name - The database name.
 * @param {number} version - The schema version number.
 * @param {string} storesJson - JSON array of store definitions.
 * @returns {Promise<void>}
 */
export function openDatabase(name, version, storesJson) {
    const stores = JSON.parse(storesJson);

    return new Promise((resolve, reject) => {
        // Close any existing connection to allow version upgrades
        if (databases.has(name)) {
            databases.get(name).close();
            databases.delete(name);
        }

        const request = indexedDB.open(name, version);

        request.onupgradeneeded = (event) => {
            const db = event.target.result;

            for (const storeDef of stores) {
                let objectStore;

                if (!db.objectStoreNames.contains(storeDef.name)) {
                    // Create new object store
                    objectStore = db.createObjectStore(storeDef.name, {
                        keyPath: storeDef.keyPath || undefined,
                        autoIncrement: !!storeDef.autoIncrement
                    });
                } else {
                    // Access existing store for index updates
                    objectStore = event.target.transaction.objectStore(storeDef.name);
                }

                // Create any new indexes that don't already exist
                if (storeDef.indexes && Array.isArray(storeDef.indexes)) {
                    for (const idxDef of storeDef.indexes) {
                        if (!objectStore.indexNames.contains(idxDef.name)) {
                            objectStore.createIndex(idxDef.name, idxDef.keyPath, {
                                unique: !!idxDef.unique,
                                multiEntry: !!idxDef.multiEntry
                            });
                        }
                    }
                }
            }
        };

        request.onsuccess = (event) => {
            const db = event.target.result;
            databases.set(name, db);

            // Handle unexpected connection closures
            db.onclose = () => {
                databases.delete(name);
            };

            db.onversionchange = () => {
                db.close();
                databases.delete(name);
            };

            resolve();
        };

        request.onerror = (event) => {
            reject(new Error(
                `Failed to open database '${name}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        request.onblocked = () => {
            reject(new Error(
                `Database '${name}' is blocked. Close other tabs using this database and retry.`
            ));
        };
    });
}

/**
 * Closes an open database connection.
 * @param {string} dbName - The database name.
 */
export function closeDatabase(dbName) {
    const db = databases.get(dbName);
    if (db) {
        db.close();
        databases.delete(dbName);
    }
}

/**
 * Deletes an entire database and all its data.
 * @param {string} dbName - The database name.
 * @returns {Promise<void>}
 */
export function deleteDatabase(dbName) {
    // Close connection first if open
    closeDatabase(dbName);

    return new Promise((resolve, reject) => {
        const request = indexedDB.deleteDatabase(dbName);

        request.onsuccess = () => resolve();
        request.onerror = (event) => {
            reject(new Error(
                `Failed to delete database '${dbName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
        request.onblocked = () => {
            reject(new Error(
                `Delete of database '${dbName}' is blocked. Close other connections first.`
            ));
        };
    });
}

// ─── Helper ──────────────────────────────────────────────────────────────

/**
 * Gets an open database connection or throws.
 * @param {string} dbName
 * @returns {IDBDatabase}
 */
function getDb(dbName) {
    const db = databases.get(dbName);
    if (!db) {
        throw new Error(
            `Database '${dbName}' is not open. Call openDatabase() first.`
        );
    }
    return db;
}

// ─── CRUD Operations ─────────────────────────────────────────────────────

/**
 * Adds a new record to an object store.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {string} dataJson - JSON string of the record to add.
 * @returns {Promise<void>}
 */
export function addRecord(dbName, storeName, dataJson, expiry) {
    const db = getDb(dbName);
    const data = JSON.parse(dataJson);
    if (expiry) {
        data._expiry = expiry;
    }

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readwrite");
        const store = tx.objectStore(storeName);
        const request = store.add(data);

        request.onsuccess = () => resolve();

        request.onerror = (event) => {
            reject(new Error(
                `Failed to add record to '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        tx.onerror = (event) => {
            reject(new Error(
                `Transaction failed on add to '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Adds or updates a record in an object store (upsert).
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {string} dataJson - JSON string of the record to put.
 * @returns {Promise<void>}
 */
export function putRecord(dbName, storeName, dataJson, expiry) {
    const db = getDb(dbName);
    const data = JSON.parse(dataJson);
    if (expiry) {
        data._expiry = expiry;
    }

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readwrite");
        const store = tx.objectStore(storeName);
        const request = store.put(data);

        request.onsuccess = () => resolve();

        request.onerror = (event) => {
            reject(new Error(
                `Failed to put record in '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        tx.onerror = (event) => {
            reject(new Error(
                `Transaction failed on put to '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Retrieves a single record by its primary key.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {*} key - The primary key value.
 * @returns {Promise<string|null>} JSON string of the record, or null if not found.
 */
export function getRecord(dbName, storeName, key) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readonly");
        const store = tx.objectStore(storeName);
        const request = store.get(key);

        request.onsuccess = (event) => {
            const result = event.target.result;
            if (result !== undefined) {
                if (result._expiry && Date.now() > result._expiry) {
                    setTimeout(() => {
                        const deleteTx = db.transaction(storeName, "readwrite");
                        deleteTx.objectStore(storeName).delete(key);
                    }, 0);
                    resolve(null);
                } else {
                    resolve(JSON.stringify(result));
                }
            } else {
                resolve(null);
            }
        };

        request.onerror = (event) => {
            reject(new Error(
                `Failed to get record from '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Retrieves all records from an object store.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @returns {Promise<string>} JSON string of an array of records.
 */
export function getAllRecords(dbName, storeName) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readonly");
        const store = tx.objectStore(storeName);
        const request = store.getAll();

        request.onsuccess = (event) => {
            const results = event.target.result || [];
            const now = Date.now();
            const validResults = [];
            const expiredKeys = [];

            for (const item of results) {
                if (item._expiry && now > item._expiry) {
                    const key = store.keyPath ? item[store.keyPath] : undefined;
                    if (key !== undefined) expiredKeys.push(key);
                } else {
                    validResults.push(item);
                }
            }

            if (expiredKeys.length > 0) {
                setTimeout(() => {
                    const deleteTx = db.transaction(storeName, "readwrite");
                    const objStore = deleteTx.objectStore(storeName);
                    expiredKeys.forEach(k => objStore.delete(k));
                }, 0);
            }

            resolve(JSON.stringify(validResults));
        };

        request.onerror = (event) => {
            reject(new Error(
                `Failed to get all records from '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Deletes a record by its primary key.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {*} key - The primary key of the record to delete.
 * @returns {Promise<void>}
 */
export function deleteRecord(dbName, storeName, key) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readwrite");
        const store = tx.objectStore(storeName);
        const request = store.delete(key);

        request.onsuccess = () => resolve();

        request.onerror = (event) => {
            reject(new Error(
                `Failed to delete record from '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        tx.onerror = (event) => {
            reject(new Error(
                `Transaction failed on delete from '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Removes all records from an object store.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @returns {Promise<void>}
 */
export function clearStore(dbName, storeName) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readwrite");
        const store = tx.objectStore(storeName);
        const request = store.clear();

        request.onsuccess = () => resolve();

        request.onerror = (event) => {
            reject(new Error(
                `Failed to clear store '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        tx.onerror = (event) => {
            reject(new Error(
                `Transaction failed on clear of '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Returns the number of records in an object store.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @returns {Promise<number>} The record count.
 */
export function countRecords(dbName, storeName) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readonly");
        const store = tx.objectStore(storeName);
        const request = store.count();

        request.onsuccess = (event) => {
            resolve(event.target.result);
        };

        request.onerror = (event) => {
            reject(new Error(
                `Failed to count records in '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Retrieves all records matching a value on a named index.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {string} indexName - The index name to query.
 * @param {*} value - The value to match.
 * @returns {Promise<string>} JSON string of an array of matching records.
 */
export function getAllByIndex(dbName, storeName, indexName, value) {
    const db = getDb(dbName);

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readonly");
        const store = tx.objectStore(storeName);

        let index;
        try {
            index = store.index(indexName);
        } catch (e) {
            reject(new Error(
                `Index '${indexName}' does not exist on store '${storeName}': ${e.message}`
            ));
            return;
        }

        const request = index.getAll(value);

        request.onsuccess = (event) => {
            const results = event.target.result || [];
            const now = Date.now();
            const validResults = [];
            const expiredKeys = [];

            for (const item of results) {
                if (item._expiry && now > item._expiry) {
                    const key = store.keyPath ? item[store.keyPath] : undefined;
                    if (key !== undefined) expiredKeys.push(key);
                } else {
                    validResults.push(item);
                }
            }

            if (expiredKeys.length > 0) {
                setTimeout(() => {
                    const deleteTx = db.transaction(storeName, "readwrite");
                    const objStore = deleteTx.objectStore(storeName);
                    expiredKeys.forEach(k => objStore.delete(k));
                }, 0);
            }

            resolve(JSON.stringify(validResults));
        };

        request.onerror = (event) => {
            reject(new Error(
                `Failed to query index '${indexName}' on '${storeName}': ${event.target.error?.message || 'Unknown error'}`
            ));
        };
    });
}

/**
 * Adds multiple records to a store in a single transaction for performance.
 * @param {string} dbName - The database name.
 * @param {string} storeName - The object store name.
 * @param {string} dataArrayJson - JSON string of an array of records to add.
 * @returns {Promise<void>}
 */
export function addBatchRecords(dbName, storeName, dataArrayJson, expiry) {
    const db = getDb(dbName);
    const items = JSON.parse(dataArrayJson);

    if (!Array.isArray(items) || items.length === 0) {
        return Promise.resolve();
    }

    return new Promise((resolve, reject) => {
        const tx = db.transaction(storeName, "readwrite");
        const store = tx.objectStore(storeName);

        for (const item of items) {
            if (expiry) {
                item._expiry = expiry;
            }
            store.put(item);
        }

        tx.oncomplete = () => resolve();

        tx.onerror = (event) => {
            reject(new Error(
                `Batch add to '${storeName}' failed: ${event.target.error?.message || 'Unknown error'}`
            ));
        };

        tx.onabort = (event) => {
            reject(new Error(
                `Batch add to '${storeName}' was aborted: ${event.target.error?.message || 'Transaction aborted'}`
            ));
        };
    });
}
