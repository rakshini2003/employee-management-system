const bus = {
  on: (name, cb) => window.addEventListener('em-' + name, (e) => cb(e.detail)),
  emit: (name, payload) => window.dispatchEvent(new CustomEvent('em-' + name, { detail: payload }))
};

export default bus;
