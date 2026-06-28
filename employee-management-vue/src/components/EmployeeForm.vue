<template>
    <div class="form-card">
        <h2>{{ employee.id ? 'Edit Employee' : 'Add Employee' }}</h2>
        <form @submit.prevent="handleSubmit" class="employee-form">
            <div class="field">
                <input v-model="employee.name" placeholder="Name" required />
            </div>
            <div class="field">
                <input v-model="employee.email" placeholder="Email" type="email" required />
            </div>
            <div class="field">
                <input v-model.number="employee.salary" placeholder="Salary" type="number" required />
            </div>
            <div class="actions">
                <button type="submit" class="btn primary">{{ employee.id ? 'Update' : 'Save' }}</button>
                <button type="button" class="btn" v-if="employee.id" @click="clearForm">Cancel</button>
            </div>
        </form>
    </div>
</template>

<script>
    import { createEmployee, updateEmployee, getEmployee } from "../services/EmployeeService";
    import bus from '../eventBus';
    export default {
        name: "EmployeeForm",
        props: {
            selectedEmployee: {
                type: Object,
                default: null
            }
        },
        data() {
            return {
                employee: {
                    id: null,
                    name: "",
                    email: "",
                    salary: 0
                }
            };
        },
        watch: {
            selectedEmployee(newVal) {
                if (newVal) {
                    this.employee = { ...newVal };
                } else {
                    this.employee = { id: null, name: "", email: "", salary: 0 };
                }
            }
        },
        methods: {
            async handleSubmit() {
                if (!this.employee.name || !this.employee.email || !this.employee.salary) {
                    this.$emit('employee-error', { message: 'All fields are required.', type: 'error' });
                    return;
                }
                try {
                    if (this.employee.id) {
                        // Update existing
                        await updateEmployee(this.employee.id, this.employee);
                        this.$emit('employee-updated', { message: 'Employee updated successfully.', type: 'success' });
                        bus.emit('notification', { message: 'Employee updated successfully.', type: 'success' });
                    } else {
                        // Create new
                        await createEmployee(this.employee);
                        this.$emit('employee-added', { message: 'Employee added successfully.', type: 'success' });
                        bus.emit('notification', { message: 'Employee added successfully.', type: 'success' });
                    }
                    this.employee = { id: null, name: "", email: "", salary: 0 };
                    bus.emit('refresh');
                    // After save, navigate back to the home list so the new employee is visible
                    if (this.$router) {
                        this.$router.push({ name: 'home' });
                    }
                } catch (error) {
                    console.error("Error saving employee:", error);
                    this.$emit('employee-error', { message: 'Failed to save employee. See console for details.', type: 'error' });
                }
            },
            clearForm() {
                this.$emit('employee-cancel');
                this.employee = { id: null, name: '', email: '', salary: 0 };
            }
        }
        ,
        async mounted() {
            // If an editing snapshot exists in sessionStorage (set by the list before navigation), use it.
            try {
                const stored = sessionStorage.getItem('editingEmployee');
                if (stored) {
                    try {
                        const parsed = JSON.parse(stored);
                        this.employee = { ...parsed };
                        sessionStorage.removeItem('editingEmployee');
                        return;
                    } catch (e) {
                        // fall through to attempt GET
                    }
                }

                // If routed with id param, load employee
                const id = this.$route && this.$route.params && this.$route.params.id;
                if (id && !this.selectedEmployee) {
                    const res = await getEmployee(id);
                    if (res && res.data) {
                        this.employee = { ...res.data };
                    }
                }
            } catch (err) {
                console.error('Failed to load employee:', err);
                this.$emit('employee-error', { message: 'Failed to load employee for editing.', type: 'error' });
            }
        }
    };
</script>
