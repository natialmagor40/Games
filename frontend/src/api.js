const API_BASE = import.meta.env.VITE_API_BASE || 'http://localhost:5174';

export async function createGame() {
	const res = await fetch(`${API_BASE}/game`, { method: 'POST' });
	return res.json();
}

export async function getGame(id) {
	const res = await fetch(`${API_BASE}/game/${id}`);
	return res.json();
}

export async function placeShips(id, placements) {
	const res = await fetch(`${API_BASE}/game/${id}/place`, {
		method: 'POST',
		headers: { 'Content-Type': 'application/json' },
		body: JSON.stringify(placements)
	});
	if (!res.ok) {
		const e = await res.json().catch(() => ({}));
		throw new Error(e.error || 'Failed to place ships');
	}
	return res.json();
}

export async function fire(id, position) {
	const res = await fetch(`${API_BASE}/game/${id}/fire`, {
		method: 'POST',
		headers: { 'Content-Type': 'application/json' },
		body: JSON.stringify(position)
	});
	if (!res.ok) {
		const e = await res.json().catch(() => ({}));
		throw new Error(e.error || 'Failed to fire');
	}
	return res.json();
}


