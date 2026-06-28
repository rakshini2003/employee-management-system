<template>
    <div class="employee-list">
        <div class="list-header">
            <input v-model="search" placeholder="Search name, email, salary" class="search" />
        </div>

        <div class="table-wrapper">
            <table class="classic-table">
                <thead>
                    <tr>
                        <th style="width:40px"></th>
                        <th>Name</th>
                        <th>Email</th>
                        <th>Salary</th>
                        <th style="width:140px">Actions</th>
                    </tr>
                </thead>
                <transition-group name="list" tag="tbody">
                    <tr v-for="employee in filtered" :key="employee.id" class="list-item">
                        <td>
                            <div class="avatar" aria-hidden="true">{{ (employee.name || ' ')[0].toUpperCase() }}</div>
                        </td>
                        <td class="td-name">{{ employee.name || '—' }}</td>
                        <td class="td-email">{{ employee.email || '—' }}</td>
                        <td class="td-salary">{{ employee.salary ?? '0' }}</td>
                        <td class="td-actions">
                            <button class="btn edit" @click="edit(employee)">Edit</button>
                            <button class="btn danger" @click="deleteEmp(employee.id)">Delete</button>
                        </td>
                    </tr>
                </transition-group>
            </table>
        </div>
    </div>
</template>

<script setup>

    import { ref, onMounted, onUnmounted, computed } from 'vue';
    import { getEmployees, deleteEmployee } from "../services/EmployeeService";
    import bus from '../eventBus';

    const emit = defineEmits(['edit-employee', 'employee-deleted', 'employee-error']);

    const employees = ref([]);
    const search = ref('');

    const filtered = computed(() => {
        const q = search.value.trim().toLowerCase();
        if (!q) return employees.value;
        return employees.value.filter(e => {
            return (e.name || '').toLowerCase().includes(q)
                || (e.email || '').toLowerCase().includes(q)
                || String(e.salary).toLowerCase().includes(q);
        });
    });

    const loadData = async () => {
        const res = await getEmployees();
        employees.value = res.data;
    };

    onMounted(() => {
        loadData();
        bus.on('refresh', () => loadData());
    });

    onUnmounted(() => {
        // no-op: listeners on window can't be easily removed here since bus.on creates anonymous function
    });

    // Expose loadData so parent can call it via ref
    defineExpose({ loadData });

    import { useRouter } from 'vue-router';
    const router = useRouter();

    const edit = (employee) => {
        // store employee snapshot so edit form can use it if GET by id isn't available
        try {
            sessionStorage.setItem('editingEmployee', JSON.stringify(employee));
        } catch (e) { /* ignore storage errors */ }
        // navigate to edit route (include id if available)
        const id = resolveId(employee) || (employee && employee.id) || '';
        router.push({ name: 'edit', params: { id } });
    };

    const resolveId = (employee) => {
        if (!employee) return null;
        return employee.id ?? employee.ID ?? employee.employeeId ?? employee.EmployeeId ?? employee._id ?? null;
    };

    const deleteEmp = async (idOrEmployee) => {
        const id = typeof idOrEmployee === 'object' ? resolveId(idOrEmployee) : idOrEmployee;
        if (!id) {
            console.warn('Delete called with missing id for', idOrEmployee);
            bus.emit('notification', { message: 'Cannot delete: missing employee id.', type: 'error' });
            return;
        }

        if (confirm("Are you sure you want to delete this employee?")) {
            try {
                // Log the attempted delete URL for easier debugging
                console.debug('Attempting DELETE /Employee/' + id);
                await deleteEmployee(id);
                await loadData();
                emit('employee-deleted', { message: 'Employee deleted successfully.', type: 'success' });
                bus.emit('notification', { message: 'Employee deleted successfully.', type: 'success' });
                bus.emit('refresh');
            } catch (err) {
                console.error('Delete failed', err);
                const status = err && err.response && err.response.status ? err.response.status : 'unknown';
                bus.emit('notification', { message: `Delete failed (status ${status}). Check console/network.`, type: 'error' });
                emit('employee-error', { message: 'Failed to delete employee. See console for details.', type: 'error' });
            }
        }
    };
</script>
