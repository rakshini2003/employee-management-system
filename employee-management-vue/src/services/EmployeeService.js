import api from '../api/axios';

// Get all employees
export const getEmployees = () => api.get('/Employee');

// Create a new employee
export const createEmployee = (employee) => api.post('/Employee', employee);

// Update an employee
export const updateEmployee = async (id, employee) => {
	// Try common update endpoint shapes
	const candidates = [
		{ method: 'put', path: `/Employee/${id}` },
		{ method: 'put', path: `/Employees/${id}` },
		{ method: 'post', path: `/Employee/Update/${id}` },
		{ method: 'put', path: `/Employee?id=${id}` }
	];

	let lastError;
	for (const c of candidates) {
		try {
			console.debug('UPDATE trying', c.method.toUpperCase(), c.path);
			if (c.method === 'put') return await api.put(c.path, employee);
			if (c.method === 'post') return await api.post(c.path, employee);
		} catch (err) {
			lastError = err;
			const status = err && err.response && err.response.status;
			if (status && status !== 404) throw err;
			// otherwise continue to next candidate
		}
	}
	throw lastError;
};

// Delete an employee
export const deleteEmployee = async (id) => {
	// Try several common endpoint variations if the server returns 404
	const candidates = [
		`/Employee/${id}`,
		`/Employees/${id}`,
		`/Employee/Delete/${id}`,
		`/Employee?id=${id}`
	];

	let lastError;
	for (const path of candidates) {
		try {
			console.debug('DELETE trying', path);
			return await api.delete(path);
		} catch (err) {
			// If 404, continue to next candidate; otherwise rethrow
			const status = err && err.response && err.response.status;
			lastError = err;
			if (status && status !== 404) {
				throw err;
			}
		}
	}
	// If all candidates failed, throw last error
	throw lastError;
};

// Get a single employee by id (try multiple common endpoint shapes)
export const getEmployee = async (id) => {
	const candidates = [
		`/Employee/${id}`,
		`/Employees/${id}`,
		`/Employee/Get/${id}`,
		`/Employee/Details/${id}`,
		`/Employee?id=${id}`
	];

	let lastError;
	for (const path of candidates) {
		try {
			console.debug('GET trying', path);
			const res = await api.get(path);
			return res;
		} catch (err) {
			lastError = err;
			const status = err && err.response && err.response.status;
			if (status && status !== 404) throw err;
			// otherwise continue trying
		}
	}
	throw lastError;
};
